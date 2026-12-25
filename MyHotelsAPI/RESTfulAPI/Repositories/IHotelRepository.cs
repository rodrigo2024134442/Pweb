using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O que se pode pedir à base de dados sobre hotéis. Fala só de entidades.
// Uma interface é um contrato: diz o que existe, não como se faz. O HotelService só conhece
// esta interface; quem diz que classe a cumpre é o Program.cs (AddScoped).
// Os GET só mostram hotéis ATIVOS (para a app, um hotel inativo não existe).
// O PUT e o DELETE trabalham com qualquer hotel (GetParaAlterarAsync).
public interface IHotelRepository
{
    // Os hotéis ativos, com filtros opcionais (null = sem esse filtro).
    Task<List<Hotel>> GetAllAsync(string? tipo, string? cidade, int? estrelas);

    // Um hotel ativo, com a morada, ou null. Só para ler.
    Task<Hotel?> GetByIdAsync(int id);

    // Um hotel, ativo ou não, com a morada e com tracking (o PUT e o DELETE alteram-no), ou null.
    Task<Hotel?> GetParaAlterarAsync(int id);

    // Existe um hotel com este id? soAtivos: só conta se estiver ativo.
    Task<bool> ExisteAsync(int id, bool soAtivos = true);

    // Já há um hotel com este nome? excetoId: no PUT, o próprio hotel não conta.
    Task<bool> NomeExisteAsync(string nome, int? excetoId = null);

    // O hotel tem alojamentos ou reservas? (não se pode apagar)
    Task<bool> TemDependentesAsync(int id);

    // Gravar: true se correu bem, false se a base de dados recusou.
    Task<bool> AddAsync(Hotel hotel);
    Task<bool> UpdateAsync(Hotel hotel);
    // Apaga o hotel e a sua morada.
    Task<bool> DeleteAsync(Hotel hotel);
}
