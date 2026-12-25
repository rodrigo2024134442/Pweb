using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Entities;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/hoteis. Sem Id: quem o dá é a base de dados.
// A morada vem aninhada (DadosMoradaDto) e a imagem em Base64 (ou null), como na ficha 6.
// O [ApiController] valida tudo antes de o método do controller começar:
// se alguma regra falhar, a resposta é 400 com "errors", e o controller nem é chamado.
/// <summary>O que se envia no POST /api/hoteis.</summary>
public class CriarHotelDto
{
    // Obrigatório, até 100 caracteres. Se faltar no JSON, fica "" e o [Required] recusa.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>MyHotels Braga Centro</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // Só aceita os dois valores de TipoEstabelecimento (Entities/Estados.cs).
    // Se não vier no JSON, fica "Hotel".
    /// <summary>"Hotel" ou "Aparthotel".</summary>
    /// <example>Hotel</example>
    [RegularExpression("^(" + TipoEstabelecimento.Hotel + "|" + TipoEstabelecimento.Aparthotel + ")$",
        ErrorMessage = "O tipo tem de ser Hotel ou Aparthotel.")]
    public string Tipo { get; set; } = TipoEstabelecimento.Hotel;

    /// <summary>O número de estrelas, de 1 a 5.</summary>
    /// <example>4</example>
    [Range(1, 5, ErrorMessage = "As estrelas têm de estar entre 1 e 5.")]
    public int Estrelas { get; set; } = 3;

    /// <summary>O texto de apresentação (opcional), até 500 caracteres.</summary>
    /// <example>Hotel no centro histórico de Braga, perto da Sé.</example>
    [StringLength(500, ErrorMessage = "A descrição tem no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    // "= true": se não vier no JSON, o hotel fica ativo (visível aos clientes).
    /// <summary>Visível aos clientes? Se não vier, fica true.</summary>
    /// <example>true</example>
    public bool Ativo { get; set; } = true;

    // A morada, aninhada: { "rua": "...", "cidade": "Braga", ... }.
    // "= new()": se não vier, fica uma morada vazia, e o [Required] da cidade recusa-a.
    /// <summary>A morada; a cidade é obrigatória.</summary>
    public DadosMoradaDto Morada { get; set; } = new();

    // A imagem (opcional), em Base64, como na ficha 6 (ver o comentário no HotelDto).
    // Que é uma imagem PNG, JPEG, GIF ou WebP, até 2 MB, verifica-o o Service (Imagens.Validar).
    /// <summary>A imagem (PNG, JPEG, GIF ou WebP, até 2 MB) em Base64, sem "data:image/...;base64," à frente; ou null, sem imagem. O exemplo é uma bola laranja de 16 x 16 píxeis.</summary>
    /// <example>iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAVElEQVR42mNgoBAw4pL40KPxH5kvUHKDkSgD0DWiA3SDmEjRjE0NEymasallojQQmUi1Hd0V1HHBwBuAK5EQkx6o5wVSXIGslomY9I5PDcWZiWIAABVAJBrTNt3kAAAAAElFTkSuQmCC</example>
    public byte[]? Imagem { get; set; }
}
