using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O que se pode pedir à base de dados sobre categorias (igual ao da ficha 6).
public interface ICategoriaRepository
{
    // Todas as categorias, pela Ordem.
    Task<List<Categoria>> GetAllAsync();

    // Uma categoria (com tracking: o PUT e o DELETE usam-na), ou null.
    Task<Categoria?> GetByIdAsync(int id);

    // Existe uma categoria com este id?
    Task<bool> ExisteAsync(int id);

    // Já há uma categoria com este nome? excetoId: no PUT, a própria não conta.
    Task<bool> NomeExisteAsync(string nome, int? excetoId = null);

    // A categoria tem alojamentos? (não se pode apagar)
    Task<bool> TemAlojamentosAsync(int id);

    Task<bool> AddAsync(Categoria categoria);
    Task<bool> UpdateAsync(Categoria categoria);
    Task<bool> DeleteAsync(Categoria categoria);
}
