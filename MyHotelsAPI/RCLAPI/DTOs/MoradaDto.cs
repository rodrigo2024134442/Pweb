using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// Uma morada, como vai (registo) e vem (hotéis) da API.
// É também o modelo do componente FormMorada: as validações avisam junto a cada campo.
// São as mesmas da API: só a cidade é obrigatória.
public class MoradaDto
{
    [StringLength(100, ErrorMessage = "A rua tem no máximo 100 caracteres.")]
    public string? Rua { get; set; }

    [StringLength(100, ErrorMessage = "A localidade tem no máximo 100 caracteres.")]
    public string? Localidade { get; set; }

    [Required(ErrorMessage = "Escreve a cidade.")]
    [StringLength(100, ErrorMessage = "A cidade tem no máximo 100 caracteres.")]
    public string? Cidade { get; set; }

    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal é assim: 3000-123.")]
    public string? CodigoPostal { get; set; }

    [StringLength(100, ErrorMessage = "O país tem no máximo 100 caracteres.")]
    public string? Pais { get; set; } = "Portugal";
}
