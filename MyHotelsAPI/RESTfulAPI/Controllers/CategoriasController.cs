using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/categorias: os mesmos da ficha 6, com alojamentos em vez de produtos.
/// <summary>As categorias de alojamentos (Quarto Duplo, Suite, Apartamento...).</summary>
[ApiController]
[Route("api/categorias")]
public class CategoriasController(ICategoriaService service) : ApiControllerBase
{
    /// <summary>Lista todas as categorias, pela ordem.</summary>
    /// <response code="200">A lista (pode vir vazia).</response>
    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    /// <summary>Uma categoria, pelo id.</summary>
    /// <param name="id">O id da categoria.</param>
    /// <response code="200">A categoria.</response>
    /// <response code="404">CATEGORIA_NAO_ENCONTRADA.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Os alojamentos de uma categoria.</summary>
    /// <param name="id">O id da categoria.</param>
    /// <response code="200">Os alojamentos (pode vir vazia).</response>
    /// <response code="404">CATEGORIA_NAO_ENCONTRADA.</response>
    [HttpGet("{id:int}/alojamentos")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<AlojamentoDto>>> GetAlojamentos(int id)
    {
        var r = await service.GetAlojamentosAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/categorias
    // O parâmetro dto vem do body do pedido: o ASP.NET Core converte o JSON num CriarCategoriaDto.
    // Se o JSON tiver erros de validação, o [ApiController] responde 400 e este método nem corre.
    /// <summary>Cria uma categoria, com a imagem em Base64 (ou null).</summary>
    /// <param name="dto">Uma categoria nova (sem id).</param>
    /// <response code="201">A categoria criada; o header Location diz onde.</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, IMAGEM_INVALIDA ou IMAGEM_DEMASIADO_GRANDE.</response>
    /// <response code="409">CATEGORIA_NOME_REPETIDO.</response>
    [Authorize(Roles = Perfis.Gestao)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Create(CriarCategoriaDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        // 201 Created + header Location: /api/categorias/{id} + a categoria criada no body.
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    // PUT /api/categorias/3
    // Dois parâmetros: o id vem do URL, o dto vem do body.
    /// <summary>Altera uma categoria: manda-se a categoria inteira (null na imagem tira-a).</summary>
    /// <param name="id">O id da categoria.</param>
    /// <param name="dto">Os novos valores.</param>
    /// <response code="204">Alterada (sem body).</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, IMAGEM_INVALIDA ou IMAGEM_DEMASIADO_GRANDE.</response>
    /// <response code="404">CATEGORIA_NAO_ENCONTRADA.</response>
    /// <response code="409">CATEGORIA_NOME_REPETIDO.</response>
    [Authorize(Roles = Perfis.Gestao)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, AtualizarCategoriaDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        // 204 No Content: correu bem, e não há nada para devolver.
        return NoContent();
    }

    // DELETE /api/categorias/3
    // 409 se a categoria tiver alojamentos (regra do CategoriaService).
    /// <summary>Apaga uma categoria, se não tiver dependentes.</summary>
    /// <param name="id">O id da categoria.</param>
    /// <response code="204">Apagada (sem body).</response>
    /// <response code="404">CATEGORIA_NAO_ENCONTRADA.</response>
    /// <response code="409">CATEGORIA_COM_ALOJAMENTOS.</response>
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
