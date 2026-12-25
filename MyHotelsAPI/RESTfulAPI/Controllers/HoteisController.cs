using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/hoteis: os mesmos da ficha 6 (listar, ver, criar, alterar, apagar).
// Os GET só mostram hotéis ativos; o PUT e o DELETE encontram qualquer hotel.
// Cada método: chama UM método do Service e escolhe o status code da resposta.
/// <summary>Os hotéis e aparthotéis.</summary>
[ApiController]
[Route("api/hoteis")]
public class HoteisController(IHotelService service) : ApiControllerBase
{
    // GET /api/hoteis?tipo=Hotel&cidade=Coimbra&estrelas=4
    // [FromQuery]: os filtros vêm da query string; os que faltarem ficam null (sem filtro).
    /// <summary>Lista os hotéis ativos, com filtros opcionais.</summary>
    /// <param name="tipo">"Hotel" ou "Aparthotel".</param>
    /// <param name="cidade">A cidade da morada (igual, não "contém").</param>
    /// <param name="estrelas">Mínimo de estrelas (1 a 5).</param>
    /// <response code="200">A lista (pode vir vazia).</response>
    [HttpGet]
    public async Task<ActionResult<List<HotelDto>>> GetAll(
        [FromQuery] string? tipo, [FromQuery] string? cidade, [FromQuery] int? estrelas)
    {
        return Ok(await service.GetAllAsync(tipo, cidade, estrelas));
    }

    /// <summary>Um hotel, pelo id.</summary>
    /// <param name="id">O id do hotel.</param>
    /// <response code="200">O hotel, com a morada.</response>
    /// <response code="404">HOTEL_NAO_ENCONTRADO.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HotelDto>> GetById(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // GET /api/hoteis/2/alojamentos: o friso de um hotel na app.
    /// <summary>Os alojamentos de um hotel.</summary>
    /// <param name="id">O id do hotel.</param>
    /// <response code="200">Os alojamentos (pode vir vazia).</response>
    /// <response code="404">HOTEL_NAO_ENCONTRADO.</response>
    [HttpGet("{id:int}/alojamentos")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<AlojamentoDto>>> GetAlojamentos(int id)
    {
        var r = await service.GetAlojamentosAsync(id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/hoteis
    // O parâmetro dto vem do body do pedido: o ASP.NET Core converte o JSON num CriarHotelDto.
    // Se o JSON tiver erros de validação, o [ApiController] responde 400 e este método nem corre.
    /// <summary>Cria um hotel, com a imagem em Base64 (ou null).</summary>
    /// <param name="dto">Um hotel novo (sem id).</param>
    /// <response code="201">O hotel criado; o header Location diz onde.</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, IMAGEM_INVALIDA ou IMAGEM_DEMASIADO_GRANDE.</response>
    /// <response code="409">HOTEL_NOME_REPETIDO.</response>
    [Authorize(Roles = Perfis.Gestao)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<HotelDto>> Create(CriarHotelDto dto)
    {
        var r = await service.CreateAsync(dto);
        if (!r.Sucesso) return Erro(r);
        // 201 Created + header Location: /api/hoteis/{id} + o hotel criado no body.
        return CreatedAtAction(nameof(GetById), new { id = r.Valor!.Id }, r.Valor);
    }

    // PUT /api/hoteis/3
    // Dois parâmetros: o id vem do URL, o dto vem do body.
    /// <summary>Altera um hotel: manda-se o hotel inteiro (null na imagem tira-a).</summary>
    /// <param name="id">O id do hotel.</param>
    /// <param name="dto">Os novos valores.</param>
    /// <response code="204">Alterado (sem body).</response>
    /// <response code="400">DADOS_INVALIDOS, JSON_INVALIDO, IMAGEM_INVALIDA ou IMAGEM_DEMASIADO_GRANDE.</response>
    /// <response code="404">HOTEL_NAO_ENCONTRADO.</response>
    /// <response code="409">HOTEL_NOME_REPETIDO.</response>
    [Authorize(Roles = Perfis.Gestao)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, AtualizarHotelDto dto)
    {
        var r = await service.UpdateAsync(id, dto);
        if (!r.Sucesso) return Erro(r);
        // 204 No Content: correu bem, e não há nada para devolver.
        return NoContent();
    }

    // DELETE /api/hoteis/3
    // 409 se o hotel tiver alojamentos ou reservas (regra do HotelService): desativa-se com um PUT.
    /// <summary>Apaga um hotel, se não tiver dependentes.</summary>
    /// <param name="id">O id do hotel.</param>
    /// <response code="204">Apagado (sem body).</response>
    /// <response code="404">HOTEL_NAO_ENCONTRADO.</response>
    /// <response code="409">HOTEL_COM_ALOJAMENTOS.</response>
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
