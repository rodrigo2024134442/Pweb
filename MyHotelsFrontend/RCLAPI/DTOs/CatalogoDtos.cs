namespace RCLAPI.DTOs;

// O que chega dos GET do catálogo. As propriedades têm os mesmos nomes do JSON da API
// (a maiúscula inicial não conta); as que a app não usa podem faltar aqui.
// byte[]: no JSON a imagem vem em Base64, e o .NET converte-a sozinho.

// GET /api/hoteis
public class HotelDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int Estrelas { get; set; }
    public string? Descricao { get; set; }
    public MoradaDto Morada { get; set; } = new();
    public byte[]? Imagem { get; set; }
}

// GET /api/categorias
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int Ordem { get; set; }
    public byte[]? Imagem { get; set; }
}

// O hotel e a categoria de um alojamento: só o id e o nome.
public class ReferenciaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
}

// GET /api/alojamentos
public class AlojamentoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    // Por noite e por unidade.
    public decimal Preco { get; set; }
    public int Capacidade { get; set; }
    public int Unidades { get; set; }
    // false: só para listagem (vê-se, mas não se pode reservar).
    public bool ParaReserva { get; set; }
    public ReferenciaDto Hotel { get; set; } = new();
    public string? Cidade { get; set; }
    public int Estrelas { get; set; }
    public ReferenciaDto Categoria { get; set; } = new();
    public byte[]? Imagem { get; set; }
}

// GET /api/alojamentos/{id}/disponibilidade?entrada=...&saida=...
public class DisponibilidadeDto
{
    public int AlojamentoId { get; set; }
    public int Noites { get; set; }
    public int UnidadesLivres { get; set; }
    public decimal PrecoNoite { get; set; }
    public decimal PrecoTotalUmaUnidade { get; set; }
}
