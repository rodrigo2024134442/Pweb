using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/alojamentos: o catálogo que a app mostra, pesquisa e filtra,
// mais o criar, alterar e apagar da ficha 6. Os GET só mostram alojamentos visíveis
// (ativos, de hotéis ativos); o PUT e o DELETE encontram qualquer alojamento.
/// <summary>Os alojamentos (quartos, suites, apartamentos).</summary>
[ApiController]
[Route("api/alojamentos")]
public class AlojamentosController(IAlojamentoService service) : ApiControllerBase
{
    // GET /api/alojamentos?cidade=Porto&estrelas=4&reservavel=true&pesquisa=vista
    // [FromQuery] num DTO: cada propriedade do FiltroAlojamentosDto vem de um parâmetro da query string.
    // O [Range(1,5)] das estrelas é validado pelo [ApiController]: estrelas=9 dá 400 DADOS_INVALIDOS.
    /// <summary>Lista os alojamentos, com filtros e pesquisa opcionais.</summary>
    /// <response code="200">A lista (pode vir vazia).</response>
    /// <response code="400">DADOS_INVALIDOS (por exemplo, estrelas fora de 1 a 5).</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<AlojamentoDto>>> GetAll([FromQuery] FiltroAlojamentosDto filtro)
    {
        return Ok(await service.GetAllAsync(filtro));
    }

    // GET /api/alojamentos/destaque
    // Vem ANTES do "{id:int}" só por arrumação: "destaque" não é um número, por isso não há confusão.
    /// <summary>Um alojamento reservável escolhido ao acaso (o destaque da página inicial).</summary>
    /// <response code="200">O alojamento em destaque.</response>
    /// <response code="404">SEM_ALOJAMENTOS_EM_DESTAQUE.</response>
    [HttpGet("destaque")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlojamentoDto>> GetDestaque()
    {
        var r = await service.GetDestaqueAsync();
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Um alojamento, pelo id.</summary>
    /// <param name="id">O id do alojamento.</param>
    /// <response code="200">O alojamento.</response>
    /// <response code="404">ALOJAMENTO_NAO_ENCONTRADO.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlojamentoDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // GET /api/alojamentos/5/disponibilidade?entrada=2026-12-20&saida=2026-12-23
    // DateOnly na query string: o formato é AAAA-MM-DD. Uma data mal escrita dá 400 DADOS_INVALIDOS.
    // "DateOnly?": se faltar uma data, chega null, e o Service responde DATAS_INVALIDAS com uma frase clara
    // (sem o "?", chegava 01/01/0001 e a mensagem seria enganadora).
    /// <summary>Quantas unidades estão livres entre duas datas, e o preço.</summary>
    /// <param name="id">O id do alojamento.</param>
    /// <param name="entrada">Data de entrada (AAAA-MM-DD).</param>
    /// <param name="saida">Data de saída (AAAA-MM-DD), depois da entrada.</param>
    /// <response code="200">A disponibilidade.</response>
    /// <response code="400">DATAS_INVALIDAS ou DADOS_INVALIDOS.</response>
    /// <response code="404">ALOJAMENTO_NAO_ENCONTRADO.</response>
    /// <response code="409">ALOJAMENTO_NAO_RESERVAVEL.</response>
    [HttpGet("{id:int}/disponibilidade")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DisponibilidadeDto>> GetDisponibilidade(
        int id, [FromQuery] DateOnly? entrada, [FromQuery] DateOnly? saida)
    {
        var r = await service.GetDisponibilidadeAsync(id, entrada, saida);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/alojamentos
    // O parâmetro dto vem do body do pedido: o ASP.NET Core converte o JSON num CriarAlojamentoDto.
    // Se o JSON tiver erros de validação, o [ApiController] responde 400 e este método nem corre.
    /// <summary>Cria um alojamento, com a imagem em Base64 (ou null).</summary>
    /// <param name="dto">Um alojamento novo (sem id).</param>
    /// <response code="201">O alojamento criado; o header Location diz onde.</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, HOTEL_INEXISTENTE, CATEGORIA_INEXISTENTE ou IMAGEM_....</response>
    /// <response code="409">ALOJAMENTO_NOME_REPETIDO.</response>
    [Authorize(Roles = Perfis.Gestao)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AlojamentoDto>> Create(CriarAlojamentoDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        // 201 Created + header Location: /api/alojamentos/{id} + o alojamento criado no body.
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    // PUT /api/alojamentos/7
    // Dois parâmetros: o id vem do URL, o dto vem do body.
    /// <summary>Altera um alojamento: manda-se o alojamento inteiro (null na imagem tira-a).</summary>
    /// <param name="id">O id do alojamento.</param>
    /// <param name="dto">Os novos valores.</param>
    /// <response code="204">Alterado (sem body).</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, HOTEL_INEXISTENTE, CATEGORIA_INEXISTENTE ou IMAGEM_....</response>
    /// <response code="404">ALOJAMENTO_NAO_ENCONTRADO.</response>
    /// <response code="409">ALOJAMENTO_NOME_REPETIDO.</response>
    [Authorize(Roles = Perfis.Gestao)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, AtualizarAlojamentoDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        // 204 No Content: correu bem, e não há nada para devolver.
        return NoContent();
    }

    // DELETE /api/alojamentos/7
    // 409 se o alojamento tiver reservas (regra do enunciado): desativa-se com um PUT.
    /// <summary>Apaga um alojamento, se não tiver dependentes.</summary>
    /// <param name="id">O id do alojamento.</param>
    /// <response code="204">Apagado (sem body).</response>
    /// <response code="404">ALOJAMENTO_NAO_ENCONTRADO.</response>
    /// <response code="409">ALOJAMENTO_COM_RESERVAS.</response>
    [Authorize(Roles = Perfis.Gestao)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await service.DeleteAsync(id);
        if (!r.Sucesso) return Erro(r);
        return NoContent();
    }
}
