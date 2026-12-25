using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O acesso à tabela Hoteis (e à Moradas): cumpre o IHotelRepository.
// (AppDbContext context): construtor primário; o ASP.NET Core passa o contexto
// (injeção de dependências, registada no Program.cs).
public class HotelRepository(AppDbContext context) : IHotelRepository
{
    public async Task<List<Hotel>> GetAllAsync(string? tipo, string? cidade, int? estrelas)
    {
        // A consulta vai-se construindo; o SQL só é enviado no ToListAsync.
        IQueryable<Hotel> consulta = context.Hoteis
            .AsNoTracking()
            .Include(h => h.morada)          // JOIN com Moradas (o Mapper precisa da cidade)
            .Where(h => h.Ativo);            // só os ativos

        if (!string.IsNullOrWhiteSpace(tipo))
            consulta = consulta.Where(h => h.Tipo == tipo);

        if (!string.IsNullOrWhiteSpace(cidade))
            consulta = consulta.Where(h => h.morada.Cidade == cidade);

        // Mínimo de estrelas: estrelas=4 devolve os de 4 e de 5.
        if (estrelas is not null)
            consulta = consulta.Where(h => h.Estrelas >= estrelas);

        return await consulta.OrderBy(h => h.Nome).ToListAsync();
    }

    public Task<Hotel?> GetByIdAsync(int id) =>
        context.Hoteis
            .AsNoTracking()
            .Include(h => h.morada)
            .FirstOrDefaultAsync(h => h.Id == id && h.Ativo);

    // Com tracking (sem AsNoTracking) e com a morada: o PUT altera os dois, o DELETE apaga os dois.
    public Task<Hotel?> GetParaAlterarAsync(int id) =>
        context.Hoteis
            .Include(h => h.morada)
            .FirstOrDefaultAsync(h => h.Id == id);

    // AnyAsync: SELECT CASE WHEN EXISTS(...). Só pergunta se existe; não traz a linha.
    public Task<bool> ExisteAsync(int id, bool soAtivos = true) =>
        context.Hoteis.AnyAsync(h => h.Id == id && (h.Ativo || !soAtivos));

    // No POST, excetoId é null, e "h.Id != null" é verdade para todos.
    public Task<bool> NomeExisteAsync(string nome, int? excetoId = null) =>
        context.Hoteis.AnyAsync(h => h.Nome == nome.Trim() && h.Id != excetoId);

    // A mesma regra da Gestão de Hotéis (HotelPages/Delete): um hotel com alojamentos
    // ou com reservas não se apaga, desativa-se. A base de dados também o recusa (Restrict).
    public async Task<bool> TemDependentesAsync(int id) =>
        await context.Alojamentos.AnyAsync(a => a.HotelId == id)
        || await context.Reservas.AnyAsync(r => r.HotelId == id);

    // Add marca o hotel (e a morada nova que leva) para INSERT; só acontece no SaveChangesAsync.
    // Depois de gravar, o EF Core escreve no objeto o Id que a base de dados deu.
    public async Task<bool> AddAsync(Hotel hotel)
    {
        context.Hoteis.Add(hotel);
        return await GravarAsync();
    }

    // O hotel já está a ser seguido pelo EF Core (veio do GetParaAlterarAsync): basta gravar.
    public Task<bool> UpdateAsync(Hotel hotel) => GravarAsync();

    // Apaga o hotel e a morada no mesmo SaveChangesAsync (o EF Core apaga primeiro o hotel,
    // que é quem aponta para a morada). Como a página Delete da Gestão de Hotéis.
    public async Task<bool> DeleteAsync(Hotel hotel)
    {
        context.Hoteis.Remove(hotel);
        context.Moradas.Remove(hotel.morada);
        return await GravarAsync();
    }

    // SaveChangesAsync gera o INSERT, UPDATE ou DELETE. Se a base de dados o recusar
    // (índice único, restrição CHECK, chave estrangeira), devolve false em vez de rebentar.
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
