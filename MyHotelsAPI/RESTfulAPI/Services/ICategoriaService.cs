using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que a API pode fazer com categorias (igual ao da ficha 6, com alojamentos em vez de produtos).
public interface ICategoriaService
{
    Task<List<CategoriaDto>> GetAllAsync();
    Task<Resultado<CategoriaDto>> GetByIdAsync(int id);
    // Os alojamentos de uma categoria (o friso "Suites", "Apartamentos"... na app).
    Task<Resultado<List<AlojamentoDto>>> GetAlojamentosAsync(int id);
    Task<Resultado<CategoriaDto>> CreateAsync(CriarCategoriaDto dto);
    Task<Resultado> UpdateAsync(int id, AtualizarCategoriaDto dto);
    Task<Resultado> DeleteAsync(int id);
}
