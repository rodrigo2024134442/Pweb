using System.Security.Claims;
using GestaoHoteis.Data;
using GestaoHoteis.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestaoHoteis.Services;

// A implementação do serviço de gestão de utilizadores. Registada como Scoped.
// As alterações usam o UserManager do Identity (é ele que sabe gravar utilizadores e
// perfis como deve ser). Numa página interativa, o UserManager pedido com @inject viveria
// enquanto o separador estivesse aberto, com dados desatualizados; por isso cada operação
// cria um scope novo (IServiceScopeFactory) e pede-lhe um UserManager fresco.
public class UtilizadoresService(IServiceScopeFactory scopeFactory,
    IDbContextFactory<ApplicationDbContext> dbFactory) : IUtilizadoresService
{
    public async Task<List<UtilizadorResumo>> ListarAsync(string? estado, string? perfil, string? pesquisa)
    {
        using var context = dbFactory.CreateDbContext();

        var consulta = context.Users.AsNoTracking();
        if (!string.IsNullOrEmpty(estado))
        {
            consulta = consulta.Where(u => u.Estado == estado);
        }
        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            consulta = consulta.Where(u => u.Email!.Contains(pesquisa)
                                        || u.Nome!.Contains(pesquisa)
                                        || u.Apelido!.Contains(pesquisa));
        }
        var utilizadores = await consulta.OrderBy(u => u.Email).ToListAsync();

        // Os perfis de cada utilizador: AspNetUserRoles (quem tem que perfil) junto com
        // AspNetRoles (o nome do perfil). É um JOIN escrito em LINQ.
        var perfis = await (from ur in context.UserRoles
                            join r in context.Roles on ur.RoleId equals r.Id
                            select new { ur.UserId, r.Name })
                           .ToListAsync();

        // Quantas reservas tem cada utilizador (GROUP BY no SQL).
        var reservas = await context.Reservas
            .GroupBy(r => r.ClienteId)
            .Select(g => new { ClienteId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.ClienteId, x => x.Total);

        var lista = utilizadores.Select(u => new UtilizadorResumo(
                u.Id, u.Email ?? "", u.NomeCompleto, u.Estado, u.DataRegisto,
                perfis.Where(p => p.UserId == u.Id).Select(p => p.Name!).OrderBy(n => n).ToList(),
                reservas.GetValueOrDefault(u.Id)))
            .ToList();

        // O filtro por perfil faz-se aqui, em memória: os perfis já foram lidos.
        if (perfil == "(sem perfil)")
        {
            lista = lista.Where(u => u.Perfis.Count == 0).ToList();
        }
        else if (!string.IsNullOrEmpty(perfil))
        {
            lista = lista.Where(u => u.Perfis.Contains(perfil)).ToList();
        }

        return lista;
    }

    public async Task<ResultadoOperacao> MudarEstadoAsync(ClaimsPrincipal quem, string utilizadorId, string novoEstado)
    {
        if (novoEstado != EstadoUtilizador.Pendente && novoEstado != EstadoUtilizador.Activo && novoEstado != EstadoUtilizador.Inactivo)
        {
            return new ResultadoOperacao(false, "Estado desconhecido.");
        }

        using var scope = scopeFactory.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var alvo = await userManager.FindByIdAsync(utilizadorId);
        if (alvo is null)
        {
            return new ResultadoOperacao(false, "Utilizador não encontrado.");
        }

        var recusa = await PodeGerir(userManager, quem, alvo);
        if (recusa is not null)
        {
            return new ResultadoOperacao(false, recusa);
        }

        alvo.Estado = novoEstado;
        await userManager.UpdateAsync(alvo);

        // Muda o "carimbo de segurança": as sessões abertas deste utilizador são
        // revalidadas (o template fá-lo a cada 30 minutos) e, se não estiver ativo, deixa de entrar.
        await userManager.UpdateSecurityStampAsync(alvo);

        return new ResultadoOperacao(true, $"{alvo.Email}: estado alterado para {novoEstado}.");
    }

    public async Task<ResultadoOperacao> AlterarPerfilAsync(ClaimsPrincipal quem, string utilizadorId, string perfil, bool adicionar)
    {
        // Regras do enunciado sobre perfis:
        // - o perfil de Administrador não se dá nem se tira pela aplicação;
        // - só o Administrador gere o perfil Funcionário;
        // - o Administrador e o Funcionário gerem o perfil Cliente.
        if (perfil == Perfis.Admin)
        {
            return new ResultadoOperacao(false, "O perfil de Administrador não é gerido pela aplicação.");
        }
        if (perfil == Perfis.Funcionario && !quem.IsInRole(Perfis.Admin))
        {
            return new ResultadoOperacao(false, "Só um Administrador pode dar ou tirar o perfil de Funcionário.");
        }
        if (perfil != Perfis.Funcionario && perfil != Perfis.Cliente)
        {
            return new ResultadoOperacao(false, "Perfil desconhecido.");
        }

        using var scope = scopeFactory.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var alvo = await userManager.FindByIdAsync(utilizadorId);
        if (alvo is null)
        {
            return new ResultadoOperacao(false, "Utilizador não encontrado.");
        }

        var recusa = await PodeGerir(userManager, quem, alvo);
        if (recusa is not null)
        {
            return new ResultadoOperacao(false, recusa);
        }

        var jaTem = await userManager.IsInRoleAsync(alvo, perfil);
        if (adicionar && !jaTem)
        {
            await userManager.AddToRoleAsync(alvo, perfil);
        }
        else if (!adicionar && jaTem)
        {
            await userManager.RemoveFromRoleAsync(alvo, perfil);
        }

        // Os perfis ficam no cookie da sessão: o utilizador só nota a mudança no próximo login
        // (ou quando a sessão for revalidada, por causa do carimbo novo).
        await userManager.UpdateSecurityStampAsync(alvo);

        return new ResultadoOperacao(true, adicionar
            ? $"{alvo.Email}: perfil {perfil} atribuído."
            : $"{alvo.Email}: perfil {perfil} retirado.");
    }

    public async Task<ResultadoOperacao> ApagarAsync(ClaimsPrincipal quem, string utilizadorId)
    {
        using var scope = scopeFactory.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var alvo = await userManager.FindByIdAsync(utilizadorId);
        if (alvo is null)
        {
            return new ResultadoOperacao(false, "Utilizador não encontrado.");
        }

        var recusa = await PodeGerir(userManager, quem, alvo);
        if (recusa is not null)
        {
            return new ResultadoOperacao(false, recusa);
        }

        // Um cliente com reservas não se apaga (perdia-se o histórico): desativa-se.
        using var context = dbFactory.CreateDbContext();
        if (await context.Reservas.AnyAsync(r => r.ClienteId == alvo.Id))
        {
            return new ResultadoOperacao(false, $"{alvo.Email} tem reservas e não pode ser apagado. Desative-o.");
        }

        var moradaId = alvo.MoradaId;
        var resultado = await userManager.DeleteAsync(alvo);
        if (!resultado.Succeeded)
        {
            return new ResultadoOperacao(false, "Não foi possível apagar: " + string.Join("; ", resultado.Errors.Select(e => e.Description)));
        }

        // A morada era só deste utilizador: apaga-se também.
        if (moradaId is not null)
        {
            await context.Moradas.Where(m => m.Id == moradaId).ExecuteDeleteAsync();
        }

        return new ResultadoOperacao(true, $"{alvo.Email} apagado.");
    }

    // Regras comuns a todas as alterações. Devolve null se "quem" pode mexer em "alvo",
    // ou a mensagem a explicar porque não.
    private static async Task<string?> PodeGerir(UserManager<ApplicationUser> userManager,
        ClaimsPrincipal quem, ApplicationUser alvo)
    {
        if (!quem.IsInRole(Perfis.Admin) && !quem.IsInRole(Perfis.Funcionario))
        {
            return "Sem permissão para gerir utilizadores.";
        }

        // Regra do enunciado: ninguém apaga, desativa ou muda o seu próprio registo.
        if (quem.FindFirstValue(ClaimTypes.NameIdentifier) == alvo.Id)
        {
            return "Não pode alterar o seu próprio registo.";
        }

        // Um Funcionário só gere clientes (e contas sem perfil): não mexe noutros
        // funcionários nem em administradores.
        if (!quem.IsInRole(Perfis.Admin))
        {
            if (await userManager.IsInRoleAsync(alvo, Perfis.Admin) || await userManager.IsInRoleAsync(alvo, Perfis.Funcionario))
            {
                return "Um Funcionário só pode gerir clientes.";
            }
        }

        // Ninguém mexe num Administrador pela aplicação.
        if (await userManager.IsInRoleAsync(alvo, Perfis.Admin))
        {
            return "Um Administrador não é gerido pela aplicação.";
        }

        return null;
    }
}
