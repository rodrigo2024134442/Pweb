namespace RESTfulAPI.DTOs;

// O que sai: a resposta de GET /api/alojamentos, /api/alojamentos/{id} e /api/alojamentos/destaque.
// É o DTO que mais mostra a diferença entre o que a base de dados guarda e o que o cliente vê:
//   - sai o Ativo? Não: os GET só devolvem alojamentos ativos de hotéis ativos (seria sempre true);
//   - o hotel e a categoria vêm aninhados, já com o nome (sem outro pedido);
//   - a cidade e as estrelas do hotel vêm também, para os cartões e os filtros.
/// <summary>Um alojamento (quarto ou apartamento), como o cliente o vê.</summary>
public class AlojamentoDto
{
    /// <summary>O id do alojamento.</summary>
    /// <example>5</example>
    public int Id { get; set; }

    /// <summary>O nome do alojamento.</summary>
    /// <example>Suite Júnior</example>
    public string Nome { get; set; } = "";

    /// <summary>A descrição.</summary>
    /// <example>Suite com sala de estar e banheira de hidromassagem.</example>
    public string Descricao { get; set; } = "";

    /// <summary>O preço por noite e por unidade, em euros.</summary>
    /// <example>262.50</example>
    public decimal Preco { get; set; }

    /// <summary>Quantos hóspedes cabem em cada unidade.</summary>
    /// <example>3</example>
    public int Capacidade { get; set; }

    /// <summary>Quantas unidades iguais o hotel tem.</summary>
    /// <example>5</example>
    public int Unidades { get; set; }

    // false: o alojamento só aparece em listagem, não se pode reservar.
    /// <summary>Pode ser reservado? (false: só listagem)</summary>
    /// <example>true</example>
    public bool ParaReserva { get; set; }

    /// <summary>O hotel: o id e o nome.</summary>
    public ReferenciaDto Hotel { get; set; } = new();

    /// <summary>A cidade do hotel.</summary>
    /// <example>Lisboa</example>
    public string? Cidade { get; set; }

    /// <summary>As estrelas do hotel.</summary>
    /// <example>5</example>
    public int Estrelas { get; set; }

    /// <summary>A categoria: o id e o nome.</summary>
    public ReferenciaDto Categoria { get; set; } = new();

    /// <summary>A imagem em Base64, ou null se o alojamento não tiver imagem.</summary>
    public byte[]? Imagem { get; set; }
}
