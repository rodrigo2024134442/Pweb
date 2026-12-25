using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que a API pode fazer com alojamentos.
public interface IAlojamentoService
{
    // Os alojamentos visíveis, com os filtros e a pesquisa da app.
    Task<List<AlojamentoDto>> GetAllAsync(FiltroAlojamentosDto filtro);

    // Um alojamento, ou ALOJAMENTO_NAO_ENCONTRADO.
    Task<Resultado<AlojamentoDto>> GetByIdAsync(int id);

    // Um alojamento reservável ao acaso (o destaque da página inicial), ou SEM_ALOJAMENTOS_EM_DESTAQUE.
    Task<Resultado<AlojamentoDto>> GetDestaqueAsync();

    // Quantas unidades estão livres entre duas datas, e quanto custa.
    // Erros: ALOJAMENTO_NAO_ENCONTRADO, DATAS_INVALIDAS, ALOJAMENTO_NAO_RESERVAVEL.
    Task<Resultado<DisponibilidadeDto>> GetDisponibilidadeAsync(int id, DateOnly? entrada, DateOnly? saida);

    // Criar: o alojamento criado, ou HOTEL_INEXISTENTE / CATEGORIA_INEXISTENTE / ALOJAMENTO_NOME_REPETIDO / IMAGEM_...
    Task<Resultado<AlojamentoDto>> CreateAsync(CriarAlojamentoDto dto);

    // Alterar: os mesmos erros do criar, e ALOJAMENTO_NAO_ENCONTRADO.
    Task<Resultado> UpdateAsync(int id, AtualizarAlojamentoDto dto);

    // Apagar: ALOJAMENTO_NAO_ENCONTRADO ou ALOJAMENTO_COM_RESERVAS.
    Task<Resultado> DeleteAsync(int id);
}
