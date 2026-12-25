using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// As reservas de quem tem sessão iniciada.
// [Authorize(Roles = Cliente)] na classe: todos os endpoints pedem um token de um Cliente.
//   sem token → 401; token de Admin ou Funcionário → 403 (esses tratam as reservas na Gestão, não aqui).
// O cliente vem SEMPRE do token (UtilizadorId), nunca do endereço.
/// <summary>As reservas do cliente com sessão iniciada: reservar, pagar (simulado) e consultar o histórico.</summary>
[ApiController]
[Route("api/reservas")]
[Authorize(Roles = Perfis.Cliente)]
public class ReservasController(IReservaService service) : ApiControllerBase
{
    /// <summary>Cria uma reserva (fica Pendente, à espera da confirmação do hotel).</summary>
    /// <response code="201">A reserva criada; o header Location diz onde.</response>
    /// <response code="400">DADOS_INVALIDOS, DATAS_INVALIDAS, RESERVA_INVALIDA ou CAPACIDADE_INSUFICIENTE.</response>
    /// <response code="409">ALOJAMENTO_NAO_RESERVAVEL ou SEM_UNIDADES.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaDto>> Criar(CriarReservaDto dto)
    {
        var r = await service.CriarAsync(UtilizadorId, dto);
        if (!r.Sucesso) return Erro(r);
        return CreatedAtAction(nameof(Obter), new { id = r.Valor!.Id }, r.Valor);
    }

    /// <summary>O histórico de reservas do cliente, da mais recente para a mais antiga.</summary>
    /// <response code="200">A lista (pode vir vazia).</response>
    [HttpGet]
    public async Task<ActionResult<List<ReservaResumoDto>>> Listar() =>
        Ok(await service.ListarAsync(UtilizadorId));

    /// <summary>Uma reserva do cliente, com os alojamentos e o pagamento.</summary>
    /// <param name="id">O id da reserva.</param>
    /// <response code="200">A reserva.</response>
    /// <response code="404">RESERVA_NAO_ENCONTRADA (não existe, ou é de outro cliente).</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservaDto>> Obter(int id)
    {
        var r = await service.ObterAsync(UtilizadorId, id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    /// <summary>Paga a reserva (simulado: demora segundo e meio e corre sempre bem).</summary>
    /// <param name="id">O id da reserva.</param>
    /// <param name="dto">O método de pagamento.</param>
    /// <response code="200">A reserva, já paga.</response>
    /// <response code="400">DADOS_INVALIDOS (método desconhecido).</response>
    /// <response code="404">RESERVA_NAO_ENCONTRADA.</response>
    /// <response code="409">RESERVA_NAO_PAGAVEL (já paga, rejeitada ou cancelada).</response>
    [HttpPost("{id:int}/pagar")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaDto>> Pagar(int id, PagarReservaDto dto)
    {
        var r = await service.PagarAsync(UtilizadorId, id, dto.Metodo);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }
}
