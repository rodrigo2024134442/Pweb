using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Entities;

// Cópia da classe da Gestão de Hotéis (GestaoHoteis/Entities/ReservaItem.cs): as duas aplicações usam a mesma
// base de dados, por isso as classes têm de corresponder às mesmas tabelas, campo a campo.
// Diferenças: o namespace (RESTfulAPI) e sem [JsonIgnore] (na API quem vai no JSON são os DTOs).
// Se a Gestão de Hotéis mudar esta classe (e fizer uma migration), copia-se a mudança para aqui.

// Uma linha de uma reserva: um alojamento e quantas unidades dele se reservam.
// É a tabela que resolve a relação muitos-para-muitos entre Reserva e Alojamento
// (uma reserva tem vários alojamentos, e um alojamento está em várias reservas).
// Cada objeto desta classe corresponde a uma linha da tabela ReservaItens.
public class ReservaItem
{
    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Relação com Reserva (obrigatória). Apagar a reserva apaga as suas linhas.
    public int ReservaId { get; set; }
    public Reserva reserva { get; set; } = null!;

    // Relação com Alojamento (obrigatória). Sem cascata: um alojamento com reservas
    // não pode ser apagado (RN).
    public int AlojamentoId { get; set; }
    public Alojamento alojamento { get; set; } = null!;

    // Quantas unidades deste alojamento se reservam (por exemplo, 2 quartos duplos).
    [Range(1, 99, ErrorMessage = "A quantidade tem de estar entre 1 e 99.")]
    public int Quantidade { get; set; } = 1;

    // Preço por noite e por unidade NO MOMENTO DA RESERVA (uma cópia do preço do alojamento).
    // Guarda-se aqui para que, se o hotel mudar o preço depois, as reservas antigas
    // continuem a mostrar o que o cliente combinou.
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoNoite { get; set; }

    // Subtotal desta linha, para o número de noites da reserva.
    public decimal Subtotal(int noites) => PrecoNoite * Quantidade * noites;
}
