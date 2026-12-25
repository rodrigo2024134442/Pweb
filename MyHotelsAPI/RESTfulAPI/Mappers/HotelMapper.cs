using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Converte entre a entidade Hotel (com a sua Morada) e os seus DTOs. Só copia: sem regras nem base de dados.
// Métodos de extensão (o "this" no primeiro parâmetro): escreve-se hotel.ToDto(),
// como se ToDto fosse um método da classe Hotel, sem mexer nela (ficha 6, 2.c.4).
// Três por entidade: ToDto (GET), ToEntity (POST) e AplicarEm (PUT).
public static class HotelMapper
{
    // Entidade → DTO de saída (GET).
    // Precisa da morada carregada (o Include no Repository): sem ela, h.morada seria null.
    public static HotelDto ToDto(this Hotel h) => new()
    {
        Id = h.Id,
        Nome = h.Nome ?? "",
        Tipo = h.Tipo,
        Estrelas = h.Estrelas,
        Descricao = h.Descricao,
        Morada = h.morada.ToDto(),
        Imagem = h.Imagem
    };

    // A morada também tem o seu ToDto. Fica aqui porque só o hotel a usa.
    public static MoradaDto ToDto(this Morada m) => new()
    {
        Rua = m.Rua,
        Localidade = m.Localidade,
        Cidade = m.Cidade,
        CodigoPostal = m.CodigoPostal,
        Pais = m.Pais
    };

    // DTO de entrada → entidade nova (POST). O hotel e a morada são criados juntos:
    // o EF Core faz os dois INSERT (primeiro a morada, para ter o MoradaId) no mesmo SaveChanges.
    public static Hotel ToEntity(this CriarHotelDto d) => new Hotel
    {
        Nome = d.Nome.Trim(),
        Tipo = d.Tipo,
        Estrelas = d.Estrelas,
        Descricao = Texto(d.Descricao),
        Ativo = d.Ativo,
        morada = new Morada(),
        // Os bytes da imagem (ou null). O nome do ficheiro (UrlImagem) é o Service que o põe.
        Imagem = d.Imagem
    }.ComMorada(d.Morada);

    // DTO de entrada → entidade que já existe (PUT).
    // A entidade veio do Repository com tracking (e com a morada): o EF Core compara-a com a
    // cópia que guardou, e o UPDATE só leva as colunas que mudaram (no hotel e na morada).
    public static void AplicarEm(this AtualizarHotelDto d, Hotel h)
    {
        h.Nome = d.Nome.Trim();
        h.Tipo = d.Tipo;
        h.Estrelas = d.Estrelas;
        h.Descricao = Texto(d.Descricao);
        h.Ativo = d.Ativo;
        h.Imagem = d.Imagem;
        h.ComMorada(d.Morada);
    }

    // Copia os campos da morada que veio no JSON para a morada do hotel (nova ou já existente).
    // Devolve o hotel, para se poder escrever new Hotel { ... }.ComMorada(...) no ToEntity.
    private static Hotel ComMorada(this Hotel h, DadosMoradaDto m)
    {
        h.morada.Rua = Texto(m.Rua);
        h.morada.Localidade = Texto(m.Localidade);
        h.morada.Cidade = Texto(m.Cidade);
        h.morada.CodigoPostal = Texto(m.CodigoPostal);
        h.morada.Pais = Texto(m.Pais);
        return h;
    }

    // Texto opcional: só espaços (ou nada) fica null; senão, sem os espaços nas pontas.
    private static string? Texto(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
