using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/auth: contas e sessões.
// O mesmo desenho dos outros controllers: cada método chama UM método do Service.
// [AllowAnonymous]: para entrar, ainda não há token.
/// <summary>Contas e sessões: registar, entrar, renovar e sair.</summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(IAuthService service) : ApiControllerBase
{
    // POST /api/auth/registar → 201 com a conta, 400 ou 409.
    /// <summary>Cria uma conta de cliente (perfil Cliente, estado Pendente).</summary>
    /// <response code="201">A conta criada, à espera de aprovação na Gestão de Hotéis.</response>
    /// <response code="400">DADOS_INVALIDOS (um campo, em "errors") ou PASSWORD_FRACA.</response>
    /// <response code="409">EMAIL_REPETIDO.</response>
    [HttpPost("registar")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContaCriadaDto>> Registar(RegistarDto dto)
    {
        var r = await service.RegistarAsync(dto);
        if (!r.Sucesso) return Erro(r);
        // 201 Created, sem Location: não há um GET para ler contas.
        return StatusCode(StatusCodes.Status201Created, r.Valor);
    }

    // POST /api/auth/entrar → 200 com os tokens, 401 ou 403.
    /// <summary>Entra: troca o email e a palavra-passe por um token de acesso e um refresh token.</summary>
    /// <response code="200">Os tokens (copie o tokenAcesso para o botão Authorize) e o utilizador.</response>
    /// <response code="401">CREDENCIAIS_INVALIDAS.</response>
    /// <response code="403">CONTA_PENDENTE (por aprovar) ou CONTA_INATIVA (desativada).</response>
    [HttpPost("entrar")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<SessaoDto>> Entrar(EntrarDto dto)
    {
        var r = await service.EntrarAsync(dto);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/auth/renovar → 200 com um par novo, ou 401.
    /// <summary>Renova: troca o refresh token por um par de tokens novo. O refresh token enviado deixa de valer.</summary>
    /// <response code="200">Os tokens novos.</response>
    /// <response code="401">SESSAO_EXPIRADA: o refresh token já não vale (é preciso entrar outra vez).</response>
    /// <response code="403">CONTA_INATIVA: a conta foi desativada.</response>
    [HttpPost("renovar")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<SessaoDto>> Renovar(RefreshTokenDto dto)
    {
        var r = await service.RenovarAsync(dto.RefreshToken);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/auth/sair → 204, sempre.
    /// <summary>Sai: o refresh token deixa de valer (a sessão já não se pode renovar).</summary>
    /// <response code="204">Feito (também se o refresh token já não existia).</response>
    [HttpPost("sair")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Sair(RefreshTokenDto dto)
    {
        await service.SairAsync(dto.RefreshToken);
        return NoContent();
    }
}
