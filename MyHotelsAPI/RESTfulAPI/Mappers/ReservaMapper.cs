using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Services;

namespace RESTfulAPI.Mappers;

// Reserva → DTOs. Precisa do que o ReservaService.Completas() carrega:
// o hotel com a morada, as linhas com o alojamento, e o pagamento.
public static class ReservaMapper
{
    public static ReservaResumoDto ToResumoDto(this Reserva r) => new(
        r.Id, r.DataReserva, r.hotel.Nome ?? "", r.hotel.morada.Cidade,
        r.DataEntrada, r.DataSaida, r.Noites, r.Itens.Sum(i => i.Quantidade), r.Total,
        r.Estado, r.pagamento?.Estado);

    public static ReservaDto ToDto(this Reserva r) => new(
        r.Id, r.DataReserva, new ReferenciaDto { Id = r.HotelId, Nome = r.hotel.Nome ?? "" }, r.hotel.morada.Cidade,
        r.DataEntrada, r.DataSaida, r.Noites, r.NumHospedes, r.Observacoes,
        r.Estado, r.MotivoRejeicao, r.DocumentoEnviadoEm,
        r.Itens.Select(i => new ReservaItemDto(
            i.AlojamentoId, i.alojamento.Nome ?? "", i.Quantidade, i.PrecoNoite, i.Subtotal(r.Noites))).ToList(),
        r.Total,
        r.pagamento is null ? null : new PagamentoDto(
            r.pagamento.Estado, r.pagamento.Metodo, r.pagamento.Valor, r.pagamento.DataPagamento, r.pagamento.Referencia),
        ReservaService.PodePagar(r));
}
