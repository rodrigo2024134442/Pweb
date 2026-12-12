namespace GestaoHoteis.Interfaces;

// O resultado de uma operação de negócio: correu bem ou não, e a mensagem a mostrar.
// Em vez de lançar exceções para casos normais (reserva já confirmada, sem unidades),
// o serviço devolve isto e a página mostra a mensagem no <Aviso>.
public record ResultadoOperacao(bool Sucesso, string Mensagem);

// O contrato do serviço das reservas: as regras de negócio do ciclo de vida de uma reserva.
// Pendente -> Confirmada ou Rejeitada; Confirmada -> Cancelada.
public interface IReservasService
{
    // Quantas unidades do alojamento estão livres entre duas datas.
    // Conta só as reservas Confirmadas que se sobrepõem ao período pedido.
    // ignorarReservaId: não contar esta reserva (para a confirmar sem se contar a si própria).
    Task<int> UnidadesLivresAsync(int alojamentoId, DateOnly entrada, DateOnly saida, int? ignorarReservaId = null);

    // Pendente -> Confirmada, se o alojamento ainda estiver disponível e houver unidades livres.
    Task<ResultadoOperacao> ConfirmarAsync(int reservaId);

    // Pendente -> Rejeitada, com o motivo (obrigatório).
    Task<ResultadoOperacao> RejeitarAsync(int reservaId, string motivo);

    // Confirmada -> Cancelada: as unidades ficam livres outra vez.
    Task<ResultadoOperacao> CancelarAsync(int reservaId);

    // "Envia" o documento de reserva ao cliente (simulado: só regista a data).
    Task<ResultadoOperacao> EnviarDocumentoAsync(int reservaId);
}
