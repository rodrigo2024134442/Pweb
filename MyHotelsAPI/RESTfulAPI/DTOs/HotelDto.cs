namespace RESTfulAPI.DTOs;

// O que sai: a resposta de GET /api/hoteis e GET /api/hoteis/{id}.
// Comparado com a entidade Hotel: sem o MoradaId (a morada vem aninhada), sem o UrlImagem
// (o nome do ficheiro) e sem o Ativo (os GET só mostram hotéis ativos, por isso seria sempre true).
// No JSON, os nomes ficam em camelCase: Nome → "nome", Estrelas → "estrelas".
/// <summary>Um hotel ou aparthotel, como sai nos GET.</summary>
public class HotelDto
{
    /// <summary>O id do hotel.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>O nome do hotel.</summary>
    /// <example>MyHotels Lisboa Avenida</example>
    public string Nome { get; set; } = "";

    /// <summary>"Hotel" ou "Aparthotel".</summary>
    /// <example>Hotel</example>
    public string Tipo { get; set; } = "";

    /// <summary>O número de estrelas, de 1 a 5.</summary>
    /// <example>5</example>
    public int Estrelas { get; set; }

    /// <summary>Texto de apresentação, ou null.</summary>
    /// <example>Hotel de luxo no coração de Lisboa, a dois passos da Avenida da Liberdade.</example>
    public string? Descricao { get; set; }

    // Objeto aninhado: { "rua": "...", "cidade": "Lisboa", ... }.
    /// <summary>A morada; a cidade é a localização do hotel.</summary>
    public MoradaDto Morada { get; set; } = new();

    // A imagem em bytes: no JSON vai como texto Base64, ou null se não tiver.
    // Como na ficha 6: não é a forma mais correta (as listagens ficam pesadas), mas assim
    // a app mostra os cartões dos hotéis com um só pedido.
    /// <summary>A imagem em Base64, ou null se o hotel não tiver imagem.</summary>
    public byte[]? Imagem { get; set; }
}
