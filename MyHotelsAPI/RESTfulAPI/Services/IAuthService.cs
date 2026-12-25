using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// O que o AuthController pode pedir: criar contas, e abrir, renovar e fechar sessões.
public interface IAuthService
{
    // POST /api/auth/registar: a conta criada; Invalido (palavra-passe fraca) ou Conflito (email repetido).
    Task<Resultado<ContaCriadaDto>> RegistarAsync(RegistarDto dto);

    // POST /api/auth/entrar: os tokens; NaoAutenticado (credenciais) ou Proibido (conta Pendente ou Inactiva).
    Task<Resultado<SessaoDto>> EntrarAsync(EntrarDto dto);

    // POST /api/auth/renovar: um par de tokens novo; NaoAutenticado se o refresh token já não valer.
    Task<Resultado<SessaoDto>> RenovarAsync(string refreshToken);

    // POST /api/auth/sair: o refresh token deixa de valer. Nunca falha (sair duas vezes não é erro).
    Task SairAsync(string refreshToken);
}
