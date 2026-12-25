using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que entra no PUT /api/categorias/{id}. Sem Id: o id vem só no URL.
// PUT substitui tudo, também a imagem: "imagem": null tira a imagem à categoria.
// Hoje tem os mesmos campos do CriarCategoriaDto, mas é outra classe: se um dia o PUT
// tiver regras diferentes do POST, muda-se só esta.
/// <summary>O que se envia no PUT /api/categorias/{id}: a categoria inteira (o id vai no URL).</summary>
public class AtualizarCategoriaDto
{
    // Obrigatório. string (e não string?) com "= """: se a app não mandar o nome,
    // fica a string vazia, e o [Required] recusa-a.
    /// <summary>O nome: obrigatório, até 100 caracteres, único.</summary>
    /// <example>Quarto Económico Duplo</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    // Posição nas listagens; se não vier no JSON, fica 0.
    /// <summary>A posição nas listagens, de 0 a 1000.</summary>
    /// <example>8</example>
    [Range(0, 1000, ErrorMessage = "A ordem tem de estar entre 0 e 1000.")]
    public int Ordem { get; set; }

    // A imagem (opcional), em Base64, ou null.
    /// <summary>A imagem (PNG, JPEG, GIF ou WebP, até 2 MB) em Base64, sem "data:image/...;base64," à frente; ou null, sem imagem. O exemplo é uma bola laranja de 16 x 16 píxeis.</summary>
    /// <example>iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAYAAAAf8/9hAAAAVElEQVR42mNgoBAw4pL40KPxH5kvUHKDkSgD0DWiA3SDmEjRjE0NEymasallojQQmUi1Hd0V1HHBwBuAK5EQkx6o5wVSXIGslomY9I5PDcWZiWIAABVAJBrTNt3kAAAAAElFTkSuQmCC</example>
    public byte[]? Imagem { get; set; }
}
