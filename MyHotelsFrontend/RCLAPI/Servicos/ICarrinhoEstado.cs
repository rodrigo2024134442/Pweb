using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Uma linha do carrinho, como se guarda: só o id do alojamento e quantas unidades.
// (O preço e o nome não se guardam: vêm sempre frescos da API.)
public record LinhaCarrinho(int AlojamentoId, int Quantidade);

// Uma linha pronta a mostrar. Livres: quantas unidades há livres nas datas escolhidas.
public record ItemCarrinho(AlojamentoDto Alojamento, int Quantidade, int Livres, int Noites)
{
    public decimal Subtotal => Alojamento.Preco * Quantidade * Noites;
    public bool Disponivel => Livres >= Quantidade;
}

// O carrinho completo para as páginas: as linhas e os avisos
// ("Um alojamento do teu carrinho já não existe e foi retirado.").
public record CarrinhoDetalhe(List<ItemCarrinho> Itens, List<string> Avisos)
{
    public decimal Total => Itens.Sum(i => i.Subtotal);
    public int Capacidade => Itens.Sum(i => i.Alojamento.Capacidade * i.Quantidade);
    public bool TudoDisponivel => Itens.All(i => i.Disponivel);
}

// A reserva que o cliente está a preparar, partilhada por toda a app (botões, contador do topo, página Carrinho).
// Duas coisas que o carrinho de uma loja não tem:
//   - é de UM SÓ hotel (regra do enunciado): o primeiro alojamento decide qual;
//   - tem datas e hóspedes, que valem para todas as linhas.
public interface ICarrinhoEstado
{
    event Action? Mudou;

    // Quantos alojamentos diferentes há (para o contador do topo).
    int Total { get; }

    // O hotel da reserva (null se o carrinho estiver vazio).
    ReferenciaDto? Hotel { get; }

    DateOnly Entrada { get; }
    DateOnly Saida { get; }
    int Noites { get; }
    int Hospedes { get; }

    Task CarregarAsync();

    // Quantas unidades deste alojamento há no carrinho (0 se não estiver).
    int QuantidadeDe(int alojamentoId);

    // Pode juntar-se ao carrinho? (vazio, ou do mesmo hotel)
    bool MesmoHotel(AlojamentoDto alojamento);

    // Põe o alojamento no carrinho com esta quantidade (ou muda a que lá está).
    Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, int quantidade);

    Task RemoverAsync(int alojamentoId);
    Task EsvaziarAsync();

    // Muda as datas e os hóspedes. Recusa datas trocadas ou no passado.
    Task<ResultadoApi> MudarEstadiaAsync(DateOnly entrada, DateOnly saida, int hospedes);

    // As linhas com os preços de agora e as unidades livres nas datas escolhidas.
    Task<ResultadoApi<CarrinhoDetalhe>> ObterDetalheAsync();
}
