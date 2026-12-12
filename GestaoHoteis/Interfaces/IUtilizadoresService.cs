using System.Security.Claims;

namespace GestaoHoteis.Interfaces;

// Um utilizador, resumido para a listagem: os dados, os perfis e quantas reservas tem.
public record UtilizadorResumo(string Id, string Email, string Nome, string Estado,
    DateTime DataRegisto, IReadOnlyList<string> Perfis, int Reservas);

// O contrato do serviço de gestão de utilizadores. As regras de quem pode fazer o quê
// estão aqui, e não nas páginas: assim valem sempre, venha o pedido de onde vier.
// "quem" é o utilizador que está a fazer a operação (o ClaimsPrincipal da sessão).
public interface IUtilizadoresService
{
    // Lista os utilizadores, opcionalmente filtrados por estado, perfil e texto (email ou nome).
    Task<List<UtilizadorResumo>> ListarAsync(string? estado, string? perfil, string? pesquisa);

    // Muda o estado (Pendente, Activo, Inactivo).
    Task<ResultadoOperacao> MudarEstadoAsync(ClaimsPrincipal quem, string utilizadorId, string novoEstado);

    // Dá (adicionar = true) ou tira (false) um perfil.
    Task<ResultadoOperacao> AlterarPerfilAsync(ClaimsPrincipal quem, string utilizadorId, string perfil, bool adicionar);

    // Apaga o utilizador, se não tiver reservas.
    Task<ResultadoOperacao> ApagarAsync(ClaimsPrincipal quem, string utilizadorId);
}
