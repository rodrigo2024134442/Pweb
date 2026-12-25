namespace RESTfulAPI.DTOs;

// Uma referência curta a outro recurso: só o id e o nome.
// Usada dentro do AlojamentoDto para o hotel e a categoria.
// No JSON fica assim: { "id": 1, "nome": "Suite" }.
/// <summary>Uma referência curta a outro recurso: só o id e o nome.</summary>
public class ReferenciaDto
{
    /// <summary>O id do recurso referido.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    // O nome, para a app o mostrar sem ter de fazer outro pedido.
    /// <summary>O nome, para a app o mostrar sem outro pedido.</summary>
    /// <example>MyHotels Lisboa Avenida</example>
    public string Nome { get; set; } = "";
}
