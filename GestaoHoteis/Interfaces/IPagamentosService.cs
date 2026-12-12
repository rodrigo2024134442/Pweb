namespace GestaoHoteis.Interfaces;

// O contrato do serviço dos pagamentos. Os pagamentos são SIMULADOS:
// não há banco nem cartões a sério, só o estado muda.
public interface IPagamentosService
{
    // Simula o resultado de um pagamento Pendente ou Falhado: sucesso = Pago, senão Falhado.
    Task<ResultadoOperacao> SimularAsync(int pagamentoId, bool sucesso);

    // Pago -> Reembolsado.
    Task<ResultadoOperacao> ReembolsarAsync(int pagamentoId);
}
