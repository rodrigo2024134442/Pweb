using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Converte entre a entidade Categoria e os seus DTOs (igual ao CategoriaMapper da ficha 6).
public static class CategoriaMapper
{
    // Entidade → DTO de saída (GET).
    public static CategoriaDto ToDto(this Categoria c) => new()
    {
        Id = c.Id,
        // "?? """: se o nome for null, usa texto vazio (o DTO não aceita null).
        Nome = c.Nome ?? "",
        Ordem = c.Ordem,
        // Os bytes, que no JSON viram texto Base64. Sem imagem, fica null.
        Imagem = c.Imagem
    };

    // DTO de entrada → entidade nova (POST).
    public static Categoria ToEntity(this CriarCategoriaDto d) => new()
    {
        Nome = d.Nome.Trim(),
        Ordem = d.Ordem,
        Imagem = d.Imagem
    };

    // DTO de entrada → entidade que já existe (PUT). A imagem também é substituída.
    public static void AplicarEm(this AtualizarCategoriaDto d, Categoria c)
    {
        c.Nome = d.Nome.Trim();
        c.Ordem = d.Ordem;
        c.Imagem = d.Imagem;
    }
}
