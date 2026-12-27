using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// As reservas do cliente: /api/reservas. Precisa de sessão: os pedidos levam o token.
public interface IReservasApi
{
    Task<ResultadoApi<ReservaDto>> CriarAsync(CriarReservaDto dados);
    Task<ResultadoApi<List<ReservaResumoDto>>> ListarAsync();
    Task<ResultadoApi<ReservaDto>> ObterAsync(int id);
    Task<ResultadoApi<ReservaDto>> PagarAsync(int id, string metodo);
}
