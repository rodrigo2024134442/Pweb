using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Converte entre a entidade Alojamento e os seus DTOs.
// O mesmo desenho do HotelMapper: ToDto (GET), ToEntity (POST), AplicarEm (PUT).
public static class AlojamentoMapper
{
    // Entidade → DTO de saída (GET).
    // Precisa do hotel (com a morada) e da categoria carregados: os Include do
    // AlojamentoRepository. Sem eles, a.hotel seria null e esta conversão rebentava.
    public static AlojamentoDto ToDto(this Alojamento a) => new()
    {
        Id = a.Id,
        Nome = a.Nome ?? "",
        Descricao = a.Descricao ?? "",
        Preco = a.Preco,
        Capacidade = a.Capacidade,
        Unidades = a.Unidades,
        ParaReserva = a.ParaReserva,
        // O hotel e a categoria vão aninhados, só com o id e o nome.
        Hotel = new ReferenciaDto { Id = a.hotel.Id, Nome = a.hotel.Nome ?? "" },
        Cidade = a.hotel.morada.Cidade,
        Estrelas = a.hotel.Estrelas,
        Categoria = new ReferenciaDto { Id = a.categoria.Id, Nome = a.categoria.Nome ?? "" },
        Imagem = a.Imagem
    };

    // DTO de entrada → entidade nova (POST).
    // Só preenche as chaves estrangeiras (HotelId, CategoriaId): para gravar, chegam.
    // O Service verifica antes que o hotel e a categoria existem.
    public static Alojamento ToEntity(this CriarAlojamentoDto d) => new()
    {
        Nome = d.Nome.Trim(),
        Descricao = d.Descricao.Trim(),
        Preco = d.Preco,
        Capacidade = d.Capacidade,
        Unidades = d.Unidades,
        Ativo = d.Ativo,
        ParaReserva = d.ParaReserva,
        HotelId = d.HotelId,
        CategoriaId = d.CategoriaId,
        Imagem = d.Imagem
    };

    // DTO de entrada → entidade que já existe (PUT). A imagem também é substituída.
    public static void AplicarEm(this AtualizarAlojamentoDto d, Alojamento a)
    {
        a.Nome = d.Nome.Trim();
        a.Descricao = d.Descricao.Trim();
        a.Preco = d.Preco;
        a.Capacidade = d.Capacidade;
        a.Unidades = d.Unidades;
        a.Ativo = d.Ativo;
        a.ParaReserva = d.ParaReserva;
        a.HotelId = d.HotelId;
        a.CategoriaId = d.CategoriaId;
        a.Imagem = d.Imagem;
    }
}
