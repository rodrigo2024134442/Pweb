using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que a API pode fazer com hotéis. Fala só de DTOs e Resultados: não sabe de HTTP nem de EF Core.
public interface IHotelService
{
    // Os hotéis ativos, com filtros opcionais. Nunca falha: no pior caso, a lista vem vazia.
    Task<List<HotelDto>> GetAllAsync(string? tipo, string? cidade, int? estrelas);

    // Um hotel, ou HOTEL_NAO_ENCONTRADO.
    Task<Resultado<HotelDto>> GetByIdAsync(int id);

    // Os alojamentos de um hotel (o "friso" do hotel na app), ou HOTEL_NAO_ENCONTRADO.
    Task<Resultado<List<AlojamentoDto>>> GetAlojamentosAsync(int id);

    // Criar: o hotel criado, ou HOTEL_NOME_REPETIDO / IMAGEM_... / GRAVACAO_RECUSADA.
    Task<Resultado<HotelDto>> CreateAsync(CriarHotelDto dto);

    // Alterar: HOTEL_NAO_ENCONTRADO, HOTEL_NOME_REPETIDO, IMAGEM_... ou GRAVACAO_RECUSADA.
    Task<Resultado> UpdateAsync(int id, AtualizarHotelDto dto);

    // Apagar: HOTEL_NAO_ENCONTRADO, HOTEL_COM_ALOJAMENTOS ou GRAVACAO_RECUSADA.
    Task<Resultado> DeleteAsync(int id);
}
