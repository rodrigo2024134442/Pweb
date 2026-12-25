using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// Cópia da classe da Gestão de Hotéis (GestaoHoteis/Entities/Hotel.cs): as duas aplicações usam a mesma
// base de dados, por isso as classes têm de corresponder às mesmas tabelas, campo a campo.
// Diferenças: o namespace (RESTfulAPI) e sem [JsonIgnore] (na API quem vai no JSON são os DTOs).
// Se a Gestão de Hotéis mudar esta classe (e fizer uma migration), copia-se a mudança para aqui.

// Um hotel ou aparthotel da cadeia.
// Cada objeto desta classe corresponde a uma linha da tabela Hoteis.
public class Hotel
{
    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Nome do estabelecimento: obrigatório, único (índice no ApplicationDbContext).
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string? Nome { get; set; }

    // "Hotel" ou "Aparthotel" (valores em TipoEstabelecimento).
    [Required]
    [StringLength(20)]
    public string Tipo { get; set; } = TipoEstabelecimento.Hotel;

    // Número de estrelas, de 1 a 5. É uma das formas de categorizar os hotéis.
    [Range(1, 5, ErrorMessage = "As estrelas têm de estar entre 1 e 5.")]
    public int Estrelas { get; set; } = 3;

    // Texto de apresentação, opcional.
    [StringLength(500, ErrorMessage = "A descrição tem no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    // Nome do ficheiro da imagem, e a imagem em si (bytes, coluna varbinary).
    [StringLength(200)]
    public string? UrlImagem { get; set; }

    public byte[]? Imagem { get; set; }

    // Um hotel inativo deixa de aparecer aos clientes (e de aceitar reservas).
    public bool Ativo { get; set; } = true;

    // Relação com Morada (obrigatória): todo o hotel tem morada. A cidade da
    // morada é a "localização" usada para categorizar os hotéis.
    // = null!: começa vazia; o EF Core preenche-a quando se pede Include(h => h.morada).
    // Não se usa = new(): um hotel lido SEM Include ficava com uma morada nova (Id 0),
    // e o EF Core, ao ligar esse hotel a um contexto, tentava gravá-la (INSERT).
    public int MoradaId { get; set; }
    public Morada morada { get; set; } = null!;

    // Navegação de coleção: os alojamentos deste hotel. Não cria coluna nesta tabela.
    public ICollection<Alojamento>? Alojamentos { get; set; }
}
