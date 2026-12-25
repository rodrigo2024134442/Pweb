using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/alojamentos. Sem Id: quem o dá é a base de dados.
// O hotel e a categoria vêm só pelo id; a imagem vem no mesmo JSON, em Base64 (ou null).
// Tem as mesmas regras da entidade Alojamento, com mensagens em português para a app mostrar.
// O [ApiController] valida tudo antes de o método do controller começar:
// se alguma regra falhar, a resposta é 400 com "errors", e o controller nem é chamado.
/// <summary>O que se envia no POST /api/alojamentos.</summary>
public class CriarAlojamentoDto : IValidatableObject
{
    // Obrigatório, até 100 caracteres. Único dentro do hotel (verifica-o o Service).
    /// <summary>O nome: obrigatório, até 100 caracteres, único dentro do hotel.</summary>
    /// <example>Quarto Duplo Económico</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    /// <summary>A descrição: obrigatória, até 500 caracteres.</summary>
    /// <example>Cama de casal, casa de banho privativa, sem vista.</example>
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(500, ErrorMessage = "A descrição tem no máximo 500 caracteres.")]
    public string Descricao { get; set; } = "";

    // Maior do que zero. Se não vier no JSON, fica 0 e o [Range] recusa.
    /// <summary>O preço por noite e por unidade, maior do que zero, com duas casas decimais no máximo (com ponto: 79.90).</summary>
    /// <example>79.90</example>
    [Range(0.01, 99999999.99, ErrorMessage = "O preço tem de ser maior do que zero.")]
    public decimal Preco { get; set; }

    /// <summary>Quantos hóspedes cabem em cada unidade, de 1 a 20.</summary>
    /// <example>2</example>
    [Range(1, 20, ErrorMessage = "A capacidade tem de estar entre 1 e 20 hóspedes.")]
    public int Capacidade { get; set; } = 2;

    // O stock: quantas unidades iguais o hotel tem.
    /// <summary>Quantas unidades iguais o hotel tem, de 0 a 999.</summary>
    /// <example>10</example>
    [Range(0, 999, ErrorMessage = "As unidades têm de estar entre 0 e 999.")]
    public int Unidades { get; set; }

    // "= true": se não vierem no JSON, o alojamento fica ativo e para reserva.
    /// <summary>Visível aos clientes? Se não vier, fica true.</summary>
    /// <example>true</example>
    public bool Ativo { get; set; } = true;

    /// <summary>Pode ser reservado? false: só aparece em listagem. Se não vier, fica true.</summary>
    /// <example>true</example>
    public bool ParaReserva { get; set; } = true;

    // Obrigatórios: 0 quer dizer que não vieram no JSON (um int que falta fica 0).
    // Se o id não existir na base de dados, quem o descobre é o AlojamentoService (400 HOTEL_INEXISTENTE).
    /// <summary>O id do hotel: obrigatório, e tem de existir.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Escolha um hotel.")]
    public int HotelId { get; set; }

    /// <summary>O id da categoria: obrigatório, e tem de existir.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Escolha uma categoria.")]
    public int CategoriaId { get; set; }

    // A imagem (opcional), em Base64, como na ficha 6.
    /// <summary>A imagem (PNG, JPEG, GIF ou WebP, até 2 MB) em Base64, sem "data:image/...;base64," à frente; ou null, sem imagem. O exemplo é uma bola laranja de 16 x 16 píxeis.</summary>
    /// <example>iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAVElEQVR42mNgoBAw4pL40KPxH5kvUHKDkSgD0DWiA3SDmEjRjE0NEymasallojQQmUi1Hd0V1HHBwBuAK5EQkx6o5wVSXIGslomY9I5PDcWZiWIAABVAJBrTNt3kAAAAAElFTkSuQmCC</example>
    public byte[]? Imagem { get; set; }

    // Regras que um atributo não consegue escrever: a que envolve dois campos (a mesma do
    // Validate da entidade Alojamento) e a das casas decimais.
    // O [ApiController] só a chama se as regras de cada campo passarem todas.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // "ativo": o nome do campo no JSON, para a app pôr o erro junto ao campo certo.
        if (Ativo && ParaReserva && Unidades <= 0)
            yield return new ValidationResult(
                "Um alojamento sem unidades não pode estar ativo e disponível para reserva.",
                ["ativo"]);

        // Na base de dados, o preço tem duas casas decimais: 79.999 seria arredondado
        // para 80.00 sem ninguém dar por isso. Mais vale recusar e dizer porquê.
        if (decimal.Round(Preco, 2) != Preco)
            yield return new ValidationResult("O preço tem no máximo duas casas decimais.", ["preco"]);
    }
}
