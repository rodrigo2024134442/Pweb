using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Com ISessaoUtilizador: o ApiClienteBase junta o token e, se ele tiver expirado, renova-o e repete o pedido.
public class ReservasApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao)
    : ApiClienteBase(fabrica, sessao), IReservasApi
{
    public Task<ResultadoApi<ReservaDto>> CriarAsync(CriarReservaDto dados) =>
        PostAsync<ReservaDto>("api/reservas", dados);

    public Task<ResultadoApi<List<ReservaResumoDto>>> ListarAsync() =>
        GetAsync<List<ReservaResumoDto>>("api/reservas");

    public Task<ResultadoApi<ReservaDto>> ObterAsync(int id) =>
        GetAsync<ReservaDto>($"api/reservas/{id}");

    public Task<ResultadoApi<ReservaDto>> PagarAsync(int id, string metodo) =>
        PostAsync<ReservaDto>($"api/reservas/{id}/pagar", new { metodo });
}
