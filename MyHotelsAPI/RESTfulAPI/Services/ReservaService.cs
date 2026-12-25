using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services;

// As reservas dos clientes: criar, consultar e pagar (simulado).
// O resto da vida de uma reserva (confirmar, rejeitar, cancelar, enviar o documento)
// é da Gestão de Hotéis. As duas aplicações escrevem nas mesmas tabelas, por isso usam
// as mesmas regras e, ao pagar, o mesmo bloqueio.
// Como na ficha 8, este Service usa o AppDbContext diretamente (sem um ReservaRepository):
// o pagamento é uma transação, e lê-se melhor com os passos todos juntos.
public class ReservaService(AppDbContext db, IAlojamentoRepository alojamentos) : IReservaService
{
    // Uma reserva não pode ter mais noites do que isto (evita datas absurdas, como o ano 9999).
    private const int MaximoNoites = 90;

    // ---------- Criar ----------
    public async Task<Resultado<ReservaDto>> CriarAsync(string clienteId, CriarReservaDto dto)
    {
        // .Value: o [Required] do DTO já garantiu que as datas vieram.
        var entrada = dto.DataEntrada!.Value;
        var saida = dto.DataSaida!.Value;

        // 1. As datas (as mesmas regras da disponibilidade).
        if (saida <= entrada)
            return Invalido(CodigosErro.DatasInvalidas, "A data de saída tem de ser depois da data de entrada.");
        if (entrada < DateOnly.FromDateTime(DateTime.Today))
            return Invalido(CodigosErro.DatasInvalidas, "A data de entrada não pode ser no passado.");
        var noites = saida.DayNumber - entrada.DayNumber;
        if (noites > MaximoNoites)
            return Invalido(CodigosErro.DatasInvalidas, $"Uma reserva tem no máximo {MaximoNoites} noites.");

        // Uma linha null no JSON ("itens": [null]) passa pelos atributos do DTO: trava-se aqui.
        if (dto.Itens.Any(i => i is null))
            return Invalido(CodigosErro.ReservaInvalida, "A reserva tem uma linha vazia.");

        // 2. Cada alojamento aparece uma só vez (duas unidades são Quantidade = 2, não duas linhas).
        var ids = dto.Itens.Select(i => i.AlojamentoId).ToList();
        if (ids.Distinct().Count() != ids.Count)
            return Invalido(CodigosErro.ReservaInvalida, "O mesmo alojamento aparece duas vezes na reserva.");

        // 3. Todos existem, estão visíveis e são para reserva.
        var escolhidos = await db.Alojamentos.AsNoTracking()
            .Where(a => ids.Contains(a.Id) && a.Ativo && a.ParaReserva && a.hotel.Ativo)
            .ToDictionaryAsync(a => a.Id);
        if (escolhidos.Count != ids.Count)
            return Conflito(CodigosErro.AlojamentoNaoReservavel, "Um dos alojamentos já não está disponível para reserva.");

        // 4. Todos do mesmo hotel (regra do enunciado).
        var hotelId = escolhidos.Values.First().HotelId;
        if (escolhidos.Values.Any(a => a.HotelId != hotelId))
            return Invalido(CodigosErro.ReservaInvalida, "Uma reserva só pode ter alojamentos de um hotel.");

        // 5. Os hóspedes cabem.
        var capacidade = dto.Itens.Sum(i => escolhidos[i.AlojamentoId].Capacidade * i.Quantidade);
        if (dto.NumHospedes > capacidade)
            return Invalido(CodigosErro.CapacidadeInsuficiente,
                $"Os alojamentos escolhidos levam {capacidade} hóspedes, e a reserva é para {dto.NumHospedes}.");

        // 6. Há unidades livres. Uma reserva Pendente não ocupa unidades: só as Confirmadas ocupam.
        //    Por isso não é preciso bloquear nada aqui; a verificação que conta é a da Gestão, ao confirmar.
        foreach (var item in dto.Itens)
        {
            var alojamento = escolhidos[item.AlojamentoId];
            var livres = Math.Max(0, alojamento.Unidades
                - await alojamentos.UnidadesOcupadasAsync(alojamento.Id, entrada, saida));
            if (livres < item.Quantidade)
                return Conflito(CodigosErro.SemUnidades, livres == 0
                    ? $"\"{alojamento.Nome}\" está esgotado nestas datas."
                    : $"Só há {livres} unidade(s) de \"{alojamento.Nome}\" nestas datas.");
        }

        // 7. Gravar. O preço é COPIADO do alojamento para a linha: se o hotel o mudar amanhã,
        //    esta reserva continua com o que o cliente viu.
        var reserva = new Reserva
        {
            ClienteId = clienteId,
            HotelId = hotelId,
            DataEntrada = entrada,
            DataSaida = saida,
            NumHospedes = dto.NumHospedes,
            Observacoes = string.IsNullOrWhiteSpace(dto.Observacoes) ? null : dto.Observacoes.Trim(),
            Estado = EstadoReserva.Pendente,
            Itens = dto.Itens.Select(i => new ReservaItem
            {
                AlojamentoId = i.AlojamentoId,
                Quantidade = i.Quantidade,
                PrecoNoite = escolhidos[i.AlojamentoId].Preco
            }).ToList()
        };
        reserva.Total = reserva.Itens.Sum(i => i.Subtotal(noites));

        db.Reservas.Add(reserva);
        // Um só SaveChanges grava a reserva e as linhas: ou tudo, ou nada (é já uma transação).
        await db.SaveChangesAsync();

        return await ObterAsync(clienteId, reserva.Id);
    }

    // ---------- Consultar ----------
    public async Task<List<ReservaResumoDto>> ListarAsync(string clienteId) =>
        (await Completas().AsNoTracking()
            .Where(r => r.ClienteId == clienteId)
            .OrderByDescending(r => r.DataReserva)
            .ToListAsync())
        .Select(r => r.ToResumoDto()).ToList();

    // Procura pelo id E pelo cliente: a reserva de outro cliente dá 404, como se não existisse.
    public async Task<Resultado<ReservaDto>> ObterAsync(string clienteId, int id)
    {
        var reserva = await Completas().AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.ClienteId == clienteId);
        return reserva is null ? NaoEncontrada() : Resultado<ReservaDto>.Ok(reserva.ToDto());
    }

    // ---------- Pagar ----------
    // Pendente ou Confirmada, e ainda não paga. Pendente também se paga: se a Gestão
    // a rejeitar depois, o pagamento passa a Reembolsado (ReservasService de lá).
    public static bool PodePagar(Reserva r) =>
        r.Estado is EstadoReserva.Pendente or EstadoReserva.Confirmada
        && r.pagamento?.Estado is (null or EstadoPagamento.Pendente or EstadoPagamento.Falhado);

    public async Task<Resultado<ReservaDto>> PagarAsync(string clienteId, int id, string metodo)
    {
        var hotelId = await db.Reservas
            .Where(r => r.Id == id && r.ClienteId == clienteId)
            .Select(r => (int?)r.HotelId)
            .FirstOrDefaultAsync();
        if (hotelId is null)
            return NaoEncontrada();

        // O "banco" demora um pouco a responder. Fica ANTES da transação, para não ter
        // a linha do hotel trancada enquanto se espera.
        await Task.Delay(TimeSpan.FromSeconds(1.5));

        // Daqui para baixo, tudo ou nada: se sair sem CommitAsync, a base de dados desfaz.
        await using var transacao = await db.Database.BeginTransactionAsync();

        // O mesmo bloqueio da Gestão (ReservasService.BloqueiaHotelAsync). Este UPDATE não muda nada,
        // mas tranca a linha do hotel até a transação acabar: se um funcionário estiver a rejeitar ou a
        // cancelar esta reserva, um dos dois espera, e nunca fica paga uma reserva já cancelada.
        await db.Hoteis.Where(h => h.Id == hotelId)
            .ExecuteUpdateAsync(s => s.SetProperty(h => h.Nome, h => h.Nome));

        // Só agora se lê a reserva: já com a decisão de quem passou primeiro.
        var reserva = await db.Reservas.Include(r => r.pagamento).FirstAsync(r => r.Id == id);
        if (!PodePagar(reserva))
            return Conflito(CodigosErro.ReservaNaoPagavel,
                reserva.pagamento?.Estado == EstadoPagamento.Pago
                    ? "Esta reserva já está paga."
                    : $"A reserva está {reserva.Estado}: não pode ser paga.");

        // Uma reserva tem no máximo um pagamento: cria-se o primeiro, ou aproveita-se o que falhou.
        var pagamento = reserva.pagamento ??= new Pagamento();
        pagamento.Valor = reserva.Total;
        pagamento.Metodo = metodo;
        pagamento.Estado = EstadoPagamento.Pago;
        pagamento.DataPagamento = DateTime.UtcNow;
        // A mesma forma de referência da Gestão: SIM-data-número (aqui, o número da reserva).
        pagamento.Referencia = $"SIM-{DateTime.UtcNow:yyyyMMdd}-{reserva.Id:D5}";
        await db.SaveChangesAsync();
        await transacao.CommitAsync();

        return await ObterAsync(clienteId, id);
    }

    // ---------- Ajudantes ----------

    // As reservas com tudo o que o Mapper precisa.
    private IQueryable<Reserva> Completas() => db.Reservas
        .Include(r => r.hotel).ThenInclude(h => h.morada)
        .Include(r => r.Itens).ThenInclude(i => i.alojamento)
        .Include(r => r.pagamento);

    private static Resultado<ReservaDto> Invalido(string codigo, string mensagem) =>
        Resultado<ReservaDto>.Invalido(codigo, mensagem);
    private static Resultado<ReservaDto> Conflito(string codigo, string mensagem) =>
        Resultado<ReservaDto>.Conflito(codigo, mensagem);
    private static Resultado<ReservaDto> NaoEncontrada() =>
        Resultado<ReservaDto>.NaoEncontrado(CodigosErro.ReservaNaoEncontrada, "Não encontrámos esta reserva.");
}
