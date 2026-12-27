using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O catálogo (público): hotéis, categorias e alojamentos. As páginas pedem esta interface.
public interface ICatalogoApi
{
    Task<ResultadoApi<List<HotelDto>>> ObterHoteisAsync();
    Task<ResultadoApi<List<CategoriaDto>>> ObterCategoriasAsync();
    Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync();
    Task<ResultadoApi<AlojamentoDto>> ObterAlojamentoAsync(int id);

    // Um alojamento ao acaso, escolhido pela API: "A nossa sugestão".
    Task<ResultadoApi<AlojamentoDto>> ObterDestaqueAsync();

    // Quantas unidades há livres entre estas datas, e quanto custa cada uma.
    Task<ResultadoApi<DisponibilidadeDto>> ObterDisponibilidadeAsync(int alojamentoId, DateOnly entrada, DateOnly saida);
}
