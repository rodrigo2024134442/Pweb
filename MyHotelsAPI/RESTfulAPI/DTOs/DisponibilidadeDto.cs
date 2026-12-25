namespace RESTfulAPI.DTOs;

// O que sai em GET /api/alojamentos/{id}/disponibilidade?entrada=...&saida=...
// A app usa-o antes de deixar o cliente escolher quantas unidades quer reservar.
// DateOnly no JSON: "2026-12-10" (só a data, sem hora).
/// <summary>Quantas unidades de um alojamento estão livres entre duas datas.</summary>
public class DisponibilidadeDto
{
    /// <summary>O id do alojamento.</summary>
    /// <example>5</example>
    public int AlojamentoId { get; set; }

    /// <summary>A data de entrada.</summary>
    /// <example>2026-12-10</example>
    public DateOnly Entrada { get; set; }

    /// <summary>A data de saída (a noite da saída não conta).</summary>
    /// <example>2026-12-12</example>
    public DateOnly Saida { get; set; }

    /// <summary>O número de noites.</summary>
    /// <example>2</example>
    public int Noites { get; set; }

    /// <summary>As unidades que o hotel tem deste alojamento.</summary>
    /// <example>5</example>
    public int Unidades { get; set; }

    // A mesma regra da Gestão de Hotéis (ReservasService): unidades menos as das reservas
    // confirmadas que se sobrepõem às datas. Nunca é negativo.
    /// <summary>As unidades livres nessas datas.</summary>
    /// <example>4</example>
    public int UnidadesLivres { get; set; }

    /// <summary>O preço por noite e por unidade.</summary>
    /// <example>262.50</example>
    public decimal PrecoNoite { get; set; }

    /// <summary>O preço de uma unidade para todas as noites (preço por noite x noites).</summary>
    /// <example>525.00</example>
    public decimal PrecoTotalUmaUnidade { get; set; }
}
