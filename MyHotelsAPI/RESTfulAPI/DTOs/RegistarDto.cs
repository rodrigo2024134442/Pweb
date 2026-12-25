using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Data;

namespace RESTfulAPI.DTOs;

// Os dados de um cliente (o enunciado pede que sejam específicos deste tipo de utilizador).
// O que entra no POST /api/auth/registar: um cliente novo do MyHotels.
// Não traz role nem estado: quem decide é a API (Cliente, Pendente). Se viessem do cliente,
// bastava mandar "role": "Admin" para ficar Admin.
// As regras da palavra-passe (maiúscula, algarismo, símbolo...) são as do Identity:
// verifica-as o UserManager, no AuthService.
/// <summary>O que se envia no POST /api/auth/registar.</summary>
public class RegistarDto
{
    /// <summary>Nome próprio.</summary>
    /// <example>Ana</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    /// <summary>Apelido.</summary>
    /// <example>Silva</example>
    [Required(ErrorMessage = "O apelido é obrigatório.")]
    [StringLength(100, ErrorMessage = "O apelido tem no máximo 100 caracteres.")]
    public string Apelido { get; set; } = "";

    /// <summary>O email, que é também o nome de utilizador.</summary>
    /// <example>ana@exemplo.pt</example>
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    /// <summary>A palavra-passe: pelo menos 6 caracteres, com maiúscula, minúscula, algarismo e símbolo.</summary>
    /// <example>Hotel.2026</example>
    [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
    public string Password { get; set; } = "";

    /// <summary>Telemóvel português: 9 algarismos, a começar por 9.</summary>
    /// <example>912345678</example>
    [Required(ErrorMessage = "O telemóvel é obrigatório.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string Telemovel { get; set; } = "";

    // O mesmo atributo de validação do ApplicationUser (módulo 11).
    /// <summary>NIF português: obrigatório, 9 algarismos, com dígito de controlo.</summary>
    /// <example>123456789</example>
    [validarNIF(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }

    // [Required] num objeto: o JSON tem de trazer "morada": { ... }. Os campos lá dentro
    // são validados pelos atributos do DadosMoradaDto (o mesmo da morada dos hotéis).
    /// <summary>A morada (obrigatória; a cidade também).</summary>
    [Required(ErrorMessage = "A morada é obrigatória.")]
    public DadosMoradaDto? Morada { get; set; }
}

// O que sai do POST /api/auth/registar: a conta criada, que ainda não pode entrar.
/// <summary>A conta acabada de criar. Estado "Pendente": falta a aprovação da Gestão de Hotéis.</summary>
public record ContaCriadaDto(string Id, string Nome, string Email, string Estado);
