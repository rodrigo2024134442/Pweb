namespace RCLAPI.DTOs;

// As reservas, iguais às da RESTfulAPI (DTOs/CriarReservaDto.cs e DTOs/ReservaDto.cs).

// O que vai no POST /api/reservas. Sem preços: quem os decide é a API.
public record CriarReservaDto(DateOnly DataEntrada, DateOnly DataSaida, int NumHospedes,
    string? Observacoes, List<CriarReservaItemDto> Itens);

public record CriarReservaItemDto(int AlojamentoId, int Quantidade);

// GET /api/reservas: uma linha do histórico.
public record ReservaResumoDto(int Id, DateTime DataReserva, string Hotel, string? Cidade,
    DateOnly DataEntrada, DateOnly DataSaida, int Noites, int Unidades, decimal Total,
    string Estado, string? EstadoPagamento);

// GET /api/reservas/{id}: a reserva completa.
public record ReservaDto(int Id, DateTime DataReserva, ReferenciaDto Hotel, string? Cidade,
    DateOnly DataEntrada, DateOnly DataSaida, int Noites, int NumHospedes, string? Observacoes,
    string Estado, string? MotivoRejeicao, DateTime? DocumentoEnviadoEm,
    List<ReservaItemDto> Itens, decimal Total, PagamentoDto? Pagamento, bool PodePagar);

public record ReservaItemDto(int AlojamentoId, string Nome, int Quantidade, decimal PrecoNoite, decimal Subtotal);

public record PagamentoDto(string Estado, string Metodo, decimal Valor, DateTime? DataPagamento, string? Referencia);
