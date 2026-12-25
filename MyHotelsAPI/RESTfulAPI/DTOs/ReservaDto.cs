namespace RESTfulAPI.DTOs;

// O que sai das reservas. São records: só levam dados, numa linha.

// O histórico (GET /api/reservas): uma linha por reserva.
/// <summary>Uma linha do histórico de reservas.</summary>
public record ReservaResumoDto(int Id, DateTime DataReserva, string Hotel, string? Cidade,
    DateOnly DataEntrada, DateOnly DataSaida, int Noites, int Unidades, decimal Total,
    string Estado, string? EstadoPagamento);

// O detalhe (GET /api/reservas/{id}). PodePagar: a API diz à app se mostra o botão Pagar,
// para a regra estar escrita num só sítio (ReservaService.PodePagar).
/// <summary>Uma reserva completa: os alojamentos, o total, o estado e o pagamento.</summary>
public record ReservaDto(int Id, DateTime DataReserva, ReferenciaDto Hotel, string? Cidade,
    DateOnly DataEntrada, DateOnly DataSaida, int Noites, int NumHospedes, string? Observacoes,
    string Estado, string? MotivoRejeicao, DateTime? DocumentoEnviadoEm,
    List<ReservaItemDto> Itens, decimal Total, PagamentoDto? Pagamento, bool PodePagar);

/// <summary>Um alojamento da reserva, com o preço por noite gravado no dia em que se reservou.</summary>
public record ReservaItemDto(int AlojamentoId, string Nome, int Quantidade, decimal PrecoNoite, decimal Subtotal);

/// <summary>O pagamento (simulado) da reserva.</summary>
public record PagamentoDto(string Estado, string Metodo, decimal Valor, DateTime? DataPagamento, string? Referencia);
