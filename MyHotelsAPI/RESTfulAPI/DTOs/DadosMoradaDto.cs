using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// A morada que entra no POST e no PUT de um hotel (dentro do CriarHotelDto e do AtualizarHotelDto),
// e a do cliente no registo (RegistarDto).
// Tem as regras da entidade Morada e mais uma, a do Hotel.ValidaMorada da Gestão de Hotéis:
// a cidade é obrigatória, porque é a "localização" do hotel mostrada aos clientes.
// O [ApiController] valida também os objetos que estão dentro do DTO: um código postal errado
// dá 400, com o erro em "errors" com o caminho do campo ("Morada.CodigoPostal").
// É outra classe que o MoradaDto (o que sai): o que entra tem validações, o que sai não precisa.
/// <summary>Uma morada, como se envia à API (hotel ou cliente).</summary>
public class DadosMoradaDto
{
    /// <summary>Rua e número (opcional), até 100 caracteres.</summary>
    /// <example>Avenida Central 50</example>
    [StringLength(100, ErrorMessage = "A rua tem no máximo 100 caracteres.")]
    public string? Rua { get; set; }

    /// <summary>Localidade (opcional), até 100 caracteres.</summary>
    /// <example>São Lázaro</example>
    [StringLength(100, ErrorMessage = "A localidade tem no máximo 100 caracteres.")]
    public string? Localidade { get; set; }

    // Obrigatória: é a localização do hotel (os filtros por cidade usam-na).
    /// <summary>Cidade: obrigatória, até 100 caracteres.</summary>
    /// <example>Braga</example>
    [Required(ErrorMessage = "A cidade é obrigatória.")]
    [StringLength(100, ErrorMessage = "A cidade tem no máximo 100 caracteres.")]
    public string? Cidade { get; set; }

    // A mesma regra da entidade Morada: quatro dígitos, hífen, três dígitos.
    /// <summary>Código postal (opcional), no formato 1234-567.</summary>
    /// <example>4700-302</example>
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string? CodigoPostal { get; set; }

    /// <summary>País (opcional), até 100 caracteres.</summary>
    /// <example>Portugal</example>
    [StringLength(100, ErrorMessage = "O país tem no máximo 100 caracteres.")]
    public string? Pais { get; set; }
}
