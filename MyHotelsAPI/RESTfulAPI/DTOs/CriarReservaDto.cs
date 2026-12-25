using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Entities;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/reservas: as datas, os hóspedes e os alojamentos escolhidos.
// Repare no que NÃO vem: o cliente (está no token), o hotel (é o dos alojamentos), os preços e o total.
// Quem diz quanto custa é a API, com os preços da tabela Alojamentos; a app nunca o diz.
/// <summary>O que se envia no POST /api/reservas.</summary>
public class CriarReservaDto
{
    // DateOnly? e [Required]: se a data faltar no JSON, dá erro em vez de ficar 01/01/0001.
    /// <summary>Data de entrada (AAAA-MM-DD).</summary>
    /// <example>2027-01-15</example>
    [Required(ErrorMessage = "A data de entrada é obrigatória.")]
    public DateOnly? DataEntrada { get; set; }

    /// <summary>Data de saída (a noite da saída não conta).</summary>
    /// <example>2027-01-18</example>
    [Required(ErrorMessage = "A data de saída é obrigatória.")]
    public DateOnly? DataSaida { get; set; }

    /// <summary>Número de hóspedes, ao todo.</summary>
    /// <example>2</example>
    [Range(1, 100, ErrorMessage = "O número de hóspedes tem de estar entre 1 e 100.")]
    public int NumHospedes { get; set; } = 1;

    /// <summary>Pedidos do cliente (opcional), até 500 caracteres.</summary>
    /// <example>Chegada depois das 22h.</example>
    [StringLength(500, ErrorMessage = "As observações têm no máximo 500 caracteres.")]
    public string? Observacoes { get; set; }

    /// <summary>Os alojamentos (todos do mesmo hotel) e quantas unidades de cada.</summary>
    [Required(ErrorMessage = "A reserva não tem alojamentos.")]
    [MinLength(1, ErrorMessage = "A reserva não tem alojamentos.")]
    public List<CriarReservaItemDto> Itens { get; set; } = [];
}

/// <summary>Um alojamento da reserva e quantas unidades.</summary>
public class CriarReservaItemDto
{
    /// <summary>O id do alojamento.</summary>
    /// <example>1</example>
    public int AlojamentoId { get; set; }

    /// <summary>Quantas unidades.</summary>
    /// <example>1</example>
    [Range(1, 99, ErrorMessage = "A quantidade tem de estar entre 1 e 99.")]
    public int Quantidade { get; set; } = 1;
}

// O que entra no POST /api/reservas/{id}/pagar. Não há número de cartão: o pagamento é simulado.
/// <summary>O método do pagamento simulado.</summary>
public class PagarReservaDto
{
    /// <summary>"Cartão", "MB Way" ou "Transferência".</summary>
    /// <example>MB Way</example>
    [Required(ErrorMessage = "Escolha o método de pagamento.")]
    [AllowedValues(MetodoPagamento.Cartao, MetodoPagamento.MbWay, MetodoPagamento.Transferencia,
        ErrorMessage = "O método tem de ser Cartão, MB Way ou Transferência.")]
    public string Metodo { get; set; } = "";
}
