using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// As conversões da conta de um cliente.
public static class ContaMapper
{
    // O nome para mostrar: "Ana Ferreira", ou o email se não houver nome.
    // Vai no token (claim "name") e na resposta do entrar.
    public static string NomeParaMostrar(this ApplicationUser u) =>
        u.NomeCompleto == "" ? u.Email ?? "" : u.NomeCompleto;

    // DTO → utilizador novo (POST /api/auth/registar). A palavra-passe não passa por aqui:
    // quem a guarda (só o hash) é o UserManager.
    public static ApplicationUser ToEntity(this RegistarDto d) => new()
    {
        UserName = d.Email.Trim(),
        Email = d.Email.Trim(),
        Nome = d.Nome.Trim(),
        Apelido = d.Apelido.Trim(),
        Telemovel = d.Telemovel,
        NIF = d.NIF,
        morada = new Morada
        {
            Rua = Limpa(d.Morada!.Rua),
            Localidade = Limpa(d.Morada.Localidade),
            Cidade = Limpa(d.Morada.Cidade),
            CodigoPostal = Limpa(d.Morada.CodigoPostal),
            Pais = Limpa(d.Morada.Pais) ?? "Portugal"
        },
        // A regra do enunciado: um cliente novo fica Pendente até a Gestão de Hotéis o aprovar.
        Estado = EstadoUtilizador.Pendente,
        // Não há envio de emails no trabalho: a conta não fica à espera de confirmação.
        EmailConfirmed = true
    };

    // Um campo opcional deixado em branco no formulário chega como "": na base de dados fica null.
    private static string? Limpa(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
