using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que um cliente pode fazer com as suas reservas. O clienteId vem sempre do token.
public interface IReservaService
{
    // POST /api/reservas: a reserva criada (Pendente), ou Invalido / Conflito com o motivo.
    Task<Resultado<ReservaDto>> CriarAsync(string clienteId, CriarReservaDto dto);

    // GET /api/reservas: o histórico, da mais recente para a mais antiga.
    Task<List<ReservaResumoDto>> ListarAsync(string clienteId);

    // GET /api/reservas/{id}: uma reserva DESTE cliente, ou NaoEncontrado.
    Task<Resultado<ReservaDto>> ObterAsync(string clienteId, int id);

    // POST /api/reservas/{id}/pagar: o pagamento simulado.
    Task<Resultado<ReservaDto>> PagarAsync(string clienteId, int id, string metodo);
}
