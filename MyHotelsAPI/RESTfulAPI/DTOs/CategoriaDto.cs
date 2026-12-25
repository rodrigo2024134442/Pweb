namespace RESTfulAPI.DTOs;

// O que sai: a resposta de GET /api/categorias e GET /api/categorias/{id}.
// Comparado com a entidade Categoria: sem o UrlImagem e sem a lista de alojamentos.
/// <summary>Uma categoria de alojamentos, como sai nos GET.</summary>
public class CategoriaDto
{
    /// <summary>O id da categoria.</summary>
    /// <example>3</example>
    public int Id { get; set; }

    /// <summary>O nome da categoria.</summary>
    /// <example>Suite</example>
    public string Nome { get; set; } = "";

    /// <summary>A posição nas listagens: a mais baixa aparece primeiro.</summary>
    /// <example>3</example>
    public int Ordem { get; set; }

    /// <summary>A imagem em Base64, ou null se a categoria não tiver imagem.</summary>
    public byte[]? Imagem { get; set; }
}
