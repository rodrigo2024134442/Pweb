using GestaoHoteis.Data;
using GestaoHoteis.Entities;
using GestaoHoteis.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoHoteis.Services;

// A implementação do serviço dos pagamentos (simulados). Registada como Scoped.
public class PagamentosService(IDbContextFactory<ApplicationDbContext> dbFactory) : IPagamentosService
{
    // Pagar ou reembolsar não pode cruzar-se com cancelar a mesma reserva: senão ficava paga uma
    // reserva já cancelada. Usa o mesmo bloqueio das decisões (ver ReservasService).
    private static async Task BloqueiaAsync(ApplicationDbContext context, int pagamentoId)
    {
        var reservaId = await context.Pagamentos
            .Where(p => p.Id == pagamentoId)
            .Select(p => p.ReservaId)
            .FirstOrDefaultAsync();
        await ReservasService.BloqueiaHotelAsync(context, reservaId);
    }

    public async Task<ResultadoOperacao> SimularAsync(int pagamentoId, bool sucesso)
    {
        using var context = dbFactory.CreateDbContext();
        await using var transacao = await context.Database.BeginTransactionAsync();
        await BloqueiaAsync(context, pagamentoId);

        var pagamento = await context.Pagamentos
            .Include(p => p.reserva)
            .FirstOrDefaultAsync(p => p.Id == pagamentoId);

        if (pagamento is null)
        {
            return new ResultadoOperacao(false, "Pagamento não encontrado.");
        }

        if (pagamento.Estado != EstadoPagamento.Pendente && pagamento.Estado != EstadoPagamento.Falhado)
        {
            return new ResultadoOperacao(false, $"Este pagamento já está {pagamento.Estado}.");
        }

        // Uma reserva rejeitada ou cancelada já não pode ser paga.
        if (pagamento.reserva.Estado is EstadoReserva.Rejeitada or EstadoReserva.Cancelada)
        {
            return new ResultadoOperacao(false, $"A reserva está {pagamento.reserva.Estado}: não pode ser paga.");
        }

        if (sucesso)
        {
            pagamento.Estado = EstadoPagamento.Pago;
            pagamento.DataPagamento = DateTime.UtcNow;
            // Referência inventada pela simulação: SIM-data-número do pagamento.
            pagamento.Referencia = $"SIM-{DateTime.UtcNow:yyyyMMdd}-{pagamento.Id:D5}";
        }
        else
        {
            pagamento.Estado = EstadoPagamento.Falhado;
            pagamento.DataPagamento = null;
        }

        await context.SaveChangesAsync();
        await transacao.CommitAsync();
        return new ResultadoOperacao(true, sucesso ? "Pagamento simulado: pago." : "Pagamento simulado: falhou.");
    }

    public async Task<ResultadoOperacao> ReembolsarAsync(int pagamentoId)
    {
        using var context = dbFactory.CreateDbContext();
        await using var transacao = await context.Database.BeginTransactionAsync();
        await BloqueiaAsync(context, pagamentoId);

        var pagamento = await context.Pagamentos.FirstOrDefaultAsync(p => p.Id == pagamentoId);

        if (pagamento is null)
        {
            return new ResultadoOperacao(false, "Pagamento não encontrado.");
        }

        if (pagamento.Estado != EstadoPagamento.Pago)
        {
            return new ResultadoOperacao(false, "Só se reembolsa um pagamento pago.");
        }

        pagamento.Estado = EstadoPagamento.Reembolsado;
        await context.SaveChangesAsync();
        await transacao.CommitAsync();
        return new ResultadoOperacao(true, "Pagamento reembolsado (simulado).");
    }
}
