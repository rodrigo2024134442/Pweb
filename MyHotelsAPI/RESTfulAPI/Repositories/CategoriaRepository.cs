using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O único sítio onde se usa o AppDbContext para as categorias: cumpre o ICategoriaRepository.
// Igual ao da ficha 6, com "alojamentos" em vez de "produtos".
public class CategoriaRepository(AppDbContext context) : ICategoriaRepository
{
    // Listagem: AsNoTracking, porque é só para ler. SELECT ... FROM Categorias ORDER BY Ordem, Nome
    public Task<List<Categoria>> GetAllAsync() =>
        context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Ordem).ThenBy(c => c.Nome)
            .ToListAsync();

    // Com tracking: o PUT e o DELETE alteram ou apagam o objeto devolvido.
    public Task<Categoria?> GetByIdAsync(int id) =>
        context.Categorias.FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> ExisteAsync(int id) =>
        context.Categorias.AnyAsync(c => c.Id == id);

    public Task<bool> NomeExisteAsync(string nome, int? excetoId = null) =>
        context.Categorias.AnyAsync(c => c.Nome == nome.Trim() && c.Id != excetoId);

    // Há algum alojamento desta categoria? Pergunta-se à tabela Alojamentos.
    public Task<bool> TemAlojamentosAsync(int id) =>
        context.Alojamentos.AnyAsync(a => a.CategoriaId == id);

    public async Task<bool> AddAsync(Categoria categoria)
    {
        context.Categorias.Add(categoria);
        return await GravarAsync();
    }

    public Task<bool> UpdateAsync(Categoria categoria) => GravarAsync();

    public async Task<bool> DeleteAsync(Categoria categoria)
    {
        context.Categorias.Remove(categoria);
        return await GravarAsync();
    }

    // Se a base de dados recusar a gravação, devolve false em vez de rebentar.
    private async Task<bool> GravarAsync()
    {
        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }
}
