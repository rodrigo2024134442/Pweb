namespace RESTfulAPI.DTOs;

// A morada de um hotel, como sai no JSON (dentro do HotelDto).
// Comparado com a entidade Morada: sem o Id (a app não precisa dele).
/// <summary>A morada de um hotel.</summary>
public class MoradaDto
{
    /// <summary>Rua e número.</summary>
    /// <example>Avenida da Liberdade 200</example>
    public string? Rua { get; set; }

    /// <summary>Localidade (freguesia ou lugar).</summary>
    /// <example>Santo António</example>
    public string? Localidade { get; set; }

    /// <summary>Cidade: a "localização" do hotel.</summary>
    /// <example>Lisboa</example>
    public string? Cidade { get; set; }

    /// <summary>Código postal, no formato 1234-567.</summary>
    /// <example>1250-147</example>
    public string? CodigoPostal { get; set; }

    /// <summary>País.</summary>
    /// <example>Portugal</example>
    public string? Pais { get; set; }
}
