using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O que se pode pedir à base de dados sobre alojamentos.
// Nos GET, os alojamentos vêm com o hotel (e a morada) e a categoria: o Mapper precisa deles.
// "Visível" = o alojamento está ativo e o seu hotel também (regra da Gestão: inativo = escondido).
public interface IAlojamentoRepository
{
    // Os alojamentos visíveis, com os filtros que vierem (os null não filtram).
    Task<List<Alojamento>> GetAllAsync(FiltroAlojamentosDto filtro);

    // Um alojamento com o hotel e a categoria, ou null. soVisiveis: só se estiver visível.
    Task<Alojamento?> GetByIdAsync(int id, bool soVisiveis = true);

    // Um alojamento, visível ou não, com tracking (o PUT e o DELETE alteram-no), ou null.
    Task<Alojamento?> GetParaAlterarAsync(int id);

    // Um alojamento visível e reservável, escolhido ao acaso; null se não houver nenhum.
    Task<Alojamento?> GetDestaqueAsync();

    // Quantas unidades deste alojamento estão ocupadas por reservas CONFIRMADAS
    // que se sobrepõem ao período [entrada, saida).
    Task<int> UnidadesOcupadasAsync(int alojamentoId, DateOnly entrada, DateOnly saida);

    // O hotel já tem um alojamento com este nome? excetoId: no PUT, o próprio não conta.
    Task<bool> NomeExisteAsync(int hotelId, string nome, int? excetoId = null);

    // O alojamento aparece em alguma reserva? (não se pode apagar)
    Task<bool> TemReservasAsync(int id);

    Task<bool> AddAsync(Alojamento alojamento);
    Task<bool> UpdateAsync(Alojamento alojamento);
    Task<bool> DeleteAsync(Alojamento alojamento);
}
