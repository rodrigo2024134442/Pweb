using GestaoHoteis.Data;
using GestaoHoteis.Entities;
using GestaoHoteis.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoHoteis.Services;

// A implementação do serviço das reservas. Registada no Program.cs como Scoped.
// Recebe a fábrica de contextos (e não um contexto): cada operação cria o seu
// contexto e liberta-o no fim, como nas páginas (ficha 5, alínea 4.h).
// (dbFactory) a seguir ao nome da classe é um construtor primário (C# 12): o parâmetro
// fica disponível em todos os métodos, e é o contentor de injeção de dependências que o entrega.
public class ReservasService(IDbContextFactory<ApplicationDbContext> dbFactory) : IReservasService
{
    // Uma decisão de cada vez por hotel. Confirmar é "ver se há unidades livres" e depois "gravar":
    // se dois funcionários confirmassem ao mesmo tempo duas reservas para o último quarto, ambos
    // viam uma unidade livre e o hotel vendia quartos a mais. Este UPDATE não muda nada (o nome fica
    // igual), mas a base de dados tranca a linha do hotel até a transação acabar: o segundo
    // espera aqui, e quando avança já lê a decisão do primeiro.
    // Tem de ser chamado dentro de uma transação e ANTES de ler a reserva.
    internal static Task BloqueiaHotelAsync(ApplicationDbContext context, int reservaId) =>
        context.Hoteis
            .Where(h => context.Reservas.Any(r => r.Id == reservaId && r.HotelId == h.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(h => h.Nome, h => h.Nome));

    public async Task<int> UnidadesLivresAsync(int alojamentoId, DateOnly entrada, DateOnly saida, int? ignorarReservaId = null)
    {
        using var context = dbFactory.CreateDbContext();
        return await LivresAsync(context, alojamentoId, entrada, saida, ignorarReservaId);
    }

    // Unidades do alojamento menos as unidades das reservas confirmadas que se sobrepõem
    // ao período. Duas estadias sobrepõem-se se uma entra antes de a outra sair e sai depois
    // de a outra entrar. Sair a 12 e entrar a 12 NÃO é sobreposição (a noite de saída não conta).
    // Critério conservador: soma todas as reservas que tocam o período, mesmo que não
    // coincidam entre si. É simples e nunca vende unidades a mais.
    private static async Task<int> LivresAsync(ApplicationDbContext context, int alojamentoId,
        DateOnly entrada, DateOnly saida, int? ignorarReservaId)
    {
        var unidades = await context.Alojamentos
            .Where(a => a.Id == alojamentoId)
            .Select(a => a.Unidades)
            .FirstOrDefaultAsync();

        var ocupadas = await context.ReservaItens
            .Where(i => i.AlojamentoId == alojamentoId
                     && i.reserva.Estado == EstadoReserva.Confirmada
                     && i.reserva.DataEntrada < saida
                     && i.reserva.DataSaida > entrada
                     && (ignorarReservaId == null || i.ReservaId != ignorarReservaId))
            .SumAsync(i => (int?)i.Quantidade) ?? 0;

        return unidades - ocupadas;
    }

    public async Task<ResultadoOperacao> ConfirmarAsync(int reservaId)
    {
        using var context = dbFactory.CreateDbContext();
        // Se sair sem CommitAsync (um return a meio ou uma exceção), nada fica gravado.
        await using var transacao = await context.Database.BeginTransactionAsync();
        await BloqueiaHotelAsync(context, reservaId);

        var reserva = await context.Reservas
            .Include(r => r.Itens).ThenInclude(i => i.alojamento)
            .FirstOrDefaultAsync(r => r.Id == reservaId);

        if (reserva is null)
        {
            return new ResultadoOperacao(false, "Reserva não encontrada.");
        }

        if (reserva.Estado != EstadoReserva.Pendente)
        {
            return new ResultadoOperacao(false, $"Só se pode confirmar uma reserva pendente (esta está {reserva.Estado}).");
        }

        // Cada linha tem de estar ativa, reservável e com unidades livres nas datas pedidas.
        foreach (var item in reserva.Itens)
        {
            var alojamento = item.alojamento;
            if (!alojamento.Ativo || !alojamento.ParaReserva)
            {
                return new ResultadoOperacao(false,
                    $"O alojamento \"{alojamento.Nome}\" já não está disponível para reserva.");
            }

            var livres = await LivresAsync(context, alojamento.Id, reserva.DataEntrada, reserva.DataSaida, reserva.Id);
            if (livres < item.Quantidade)
            {
                return new ResultadoOperacao(false,
                    $"Sem unidades suficientes de \"{alojamento.Nome}\" nestas datas: pedidas {item.Quantidade}, livres {Math.Max(livres, 0)}.");
            }
        }

        reserva.Estado = EstadoReserva.Confirmada;
        reserva.MotivoRejeicao = null;
        await context.SaveChangesAsync();
        await transacao.CommitAsync();
        return new ResultadoOperacao(true, "Reserva confirmada.");
    }

    public async Task<ResultadoOperacao> RejeitarAsync(int reservaId, string motivo)
    {
        motivo = motivo?.Trim() ?? "";
        if (motivo.Length == 0)
        {
            return new ResultadoOperacao(false, "Indique o motivo da rejeição.");
        }

        if (motivo.Length > 300)
        {
            return new ResultadoOperacao(false, "O motivo tem no máximo 300 caracteres.");
        }

        using var context = dbFactory.CreateDbContext();
        await using var transacao = await context.Database.BeginTransactionAsync();
        await BloqueiaHotelAsync(context, reservaId);

        var reserva = await context.Reservas
            .Include(r => r.pagamento)
            .FirstOrDefaultAsync(r => r.Id == reservaId);

        if (reserva is null)
        {
            return new ResultadoOperacao(false, "Reserva não encontrada.");
        }

        if (reserva.Estado != EstadoReserva.Pendente)
        {
            return new ResultadoOperacao(false, $"Só se pode rejeitar uma reserva pendente (esta está {reserva.Estado}).");
        }

        reserva.Estado = EstadoReserva.Rejeitada;
        reserva.MotivoRejeicao = motivo;
        EncerraPagamento(reserva);
        await context.SaveChangesAsync();
        await transacao.CommitAsync();
        return new ResultadoOperacao(true, "Reserva rejeitada.");
    }

    public async Task<ResultadoOperacao> CancelarAsync(int reservaId)
    {
        using var context = dbFactory.CreateDbContext();
        // Se sair sem CommitAsync (um return a meio ou uma exceção), nada fica gravado.
        await using var transacao = await context.Database.BeginTransactionAsync();
        await BloqueiaHotelAsync(context, reservaId);

        var reserva = await context.Reservas
            .Include(r => r.pagamento)
            .FirstOrDefaultAsync(r => r.Id == reservaId);

        if (reserva is null)
        {
            return new ResultadoOperacao(false, "Reserva não encontrada.");
        }

        if (reserva.Estado != EstadoReserva.Confirmada)
        {
            return new ResultadoOperacao(false, $"Só se pode cancelar uma reserva confirmada (esta está {reserva.Estado}).");
        }

        // As unidades ficam livres sozinhas: a disponibilidade calcula-se só com as
        // reservas Confirmadas, e esta deixa de o ser.
        reserva.Estado = EstadoReserva.Cancelada;
        EncerraPagamento(reserva);
        await context.SaveChangesAsync();
        await transacao.CommitAsync();
        return new ResultadoOperacao(true, "Reserva cancelada. As unidades ficaram livres.");
    }

    public async Task<ResultadoOperacao> EnviarDocumentoAsync(int reservaId)
    {
        using var context = dbFactory.CreateDbContext();
        var reserva = await context.Reservas
            .Include(r => r.cliente)
            .FirstOrDefaultAsync(r => r.Id == reservaId);

        if (reserva is null)
        {
            return new ResultadoOperacao(false, "Reserva não encontrada.");
        }

        if (reserva.Estado != EstadoReserva.Confirmada)
        {
            return new ResultadoOperacao(false, "O documento só é enviado para reservas confirmadas.");
        }

        // Simulação: não se envia email nenhum, regista-se só a data.
        reserva.DocumentoEnviadoEm = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return new ResultadoOperacao(true, $"Documento de reserva enviado para {reserva.cliente.Email} (simulado).");
    }

    // Uma reserva rejeitada ou cancelada já não vai ser paga: se foi paga, é reembolsada;
    // se estava por pagar, o pagamento fica falhado. Sem pagamento, não há nada a fazer.
    private static void EncerraPagamento(Reserva reserva)
    {
        var pagamento = reserva.pagamento;
        if (pagamento is null)
        {
            return;
        }

        if (pagamento.Estado == EstadoPagamento.Pago)
        {
            pagamento.Estado = EstadoPagamento.Reembolsado;
        }
        else if (pagamento.Estado == EstadoPagamento.Pendente)
        {
            pagamento.Estado = EstadoPagamento.Falhado;
        }
    }
}
