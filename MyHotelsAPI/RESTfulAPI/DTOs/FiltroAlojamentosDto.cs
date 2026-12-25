using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// Os filtros de GET /api/alojamentos, todos opcionais, numa só classe.
// Vêm da query string: /api/alojamentos?hotelId=1&categoriaId=3&estrelas=4&reservavel=true
// No controller o parâmetro tem [FromQuery]: o ASP.NET Core preenche cada propriedade
// com o valor do mesmo nome que vier no URL. Se não vier, fica null (sem esse filtro).
// Assim o controller tem um parâmetro em vez de seis, e o Swagger mostra cada filtro.
/// <summary>Os filtros da listagem de alojamentos (todos opcionais).</summary>
public class FiltroAlojamentosDto
{
    /// <summary>Só os deste hotel.</summary>
    /// <example>1</example>
    public int? HotelId { get; set; }

    /// <summary>Só os desta categoria.</summary>
    /// <example>3</example>
    public int? CategoriaId { get; set; }

    /// <summary>Só os de hotéis nesta cidade.</summary>
    /// <example>Lisboa</example>
    public string? Cidade { get; set; }

    // Mínimo de estrelas: 4 devolve os hotéis de 4 e 5 estrelas.
    /// <summary>Só os de hotéis com pelo menos estas estrelas (1 a 5).</summary>
    /// <example>4</example>
    [Range(1, 5, ErrorMessage = "As estrelas têm de estar entre 1 e 5.")]
    public int? Estrelas { get; set; }

    /// <summary>true: só os reserváveis; false: só os de listagem.</summary>
    /// <example>true</example>
    public bool? Reservavel { get; set; }

    /// <summary>Texto a procurar no nome ou na descrição.</summary>
    /// <example>suite</example>
    public string? Pesquisa { get; set; }
}
