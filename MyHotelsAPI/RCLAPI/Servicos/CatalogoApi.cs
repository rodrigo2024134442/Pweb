using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Sem ISessaoUtilizador: o catálogo é público, os pedidos não levam token.
public class CatalogoApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), ICatalogoApi
{
    public Task<ResultadoApi<List<HotelDto>>> ObterHoteisAsync() => GetAsync<List<HotelDto>>("api/hoteis");

    public Task<ResultadoApi<List<CategoriaDto>>> ObterCategoriasAsync() => GetAsync<List<CategoriaDto>>("api/categorias");

    public Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync() => GetAsync<List<AlojamentoDto>>("api/alojamentos");

    public Task<ResultadoApi<AlojamentoDto>> ObterAlojamentoAsync(int id) => GetAsync<AlojamentoDto>($"api/alojamentos/{id}");

    public Task<ResultadoApi<AlojamentoDto>> ObterDestaqueAsync() => GetAsync<AlojamentoDto>("api/alojamentos/destaque");

    // yyyy-MM-dd: o formato de data que a API espera, seja qual for a língua do computador ou do telemóvel.
    public Task<ResultadoApi<DisponibilidadeDto>> ObterDisponibilidadeAsync(int alojamentoId, DateOnly entrada, DateOnly saida) =>
        GetAsync<DisponibilidadeDto>(
            $"api/alojamentos/{alojamentoId}/disponibilidade?entrada={entrada:yyyy-MM-dd}&saida={saida:yyyy-MM-dd}");
}
