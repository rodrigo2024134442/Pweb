using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// O carrinho guarda-se no dispositivo (localStorage), com ou sem sessão: um visitante escolhe hotel, datas
// e alojamentos, e só precisa de entrar para finalizar. Como não sai do dispositivo, não se perde ao entrar.
// As regras aplicam-se aqui para o cliente perceber logo o que se passa; a validação a sério
// é na API, quando a reserva é criada.
public class CarrinhoLocal(IArmazenamentoLocal armazenamento, ICatalogoApi catalogo) : ICarrinhoEstado
{
    private const string Chave = "myhotels.carrinho";
    private const int MaximoNoites = 90;   // o mesmo limite da API

    // O que fica escrito no localStorage, em JSON.
    private class Guardado
    {
        public ReferenciaDto? Hotel { get; set; }
        public DateOnly Entrada { get; set; }
        public DateOnly Saida { get; set; }
        public int Hospedes { get; set; } = 2;
        public List<LinhaCarrinho> Linhas { get; set; } = [];
    }

    private Guardado dados = ComDatasValidas(new Guardado());

    // A leitura do localStorage, feita uma só vez (as chamadas seguintes esperam pela mesma).
    private Task? carregamento;

    public event Action? Mudou;

    public int Total => dados.Linhas.Count;
    public ReferenciaDto? Hotel => dados.Linhas.Count == 0 ? null : dados.Hotel;
    public DateOnly Entrada => dados.Entrada;
    public DateOnly Saida => dados.Saida;
    public int Noites => dados.Saida.DayNumber - dados.Entrada.DayNumber;
    public int Hospedes => dados.Hospedes;

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        dados = ComDatasValidas(await armazenamento.LerAsync<Guardado>(Chave) ?? new Guardado());
        Mudou?.Invoke();
    }

    // Sem datas, ou com datas que já passaram (o carrinho ficou guardado da semana passada): propõe amanhã, uma noite.
    private static Guardado ComDatasValidas(Guardado g)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        if (g.Entrada < hoje || g.Saida <= g.Entrada)
        {
            g.Entrada = hoje.AddDays(1);
            g.Saida = hoje.AddDays(2);
        }
        return g;
    }

    public int QuantidadeDe(int alojamentoId) =>
        dados.Linhas.FirstOrDefault(l => l.AlojamentoId == alojamentoId)?.Quantidade ?? 0;

    public bool MesmoHotel(AlojamentoDto alojamento) => Hotel is null || Hotel.Id == alojamento.Hotel.Id;

    public async Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, int quantidade)
    {
        await CarregarAsync();

        if (!alojamento.ParaReserva)
            return ResultadoApi.Falha("ALOJAMENTO_NAO_RESERVAVEL", $"{alojamento.Nome}: de momento não se pode reservar.");
        if (!MesmoHotel(alojamento))
            return ResultadoApi.Falha("OUTRO_HOTEL", $"Uma reserva é de um só hotel, e o teu carrinho é do {Hotel!.Nome}.");
        if (quantidade < 1 || quantidade > alojamento.Unidades)
            return ResultadoApi.Falha("QUANTIDADE_INVALIDA", $"Podes reservar de 1 a {alojamento.Unidades} unidades.");

        dados.Hotel = alojamento.Hotel;
        // Troca a linha no mesmo sítio da lista (ou acrescenta-a no fim).
        var posicao = dados.Linhas.FindIndex(l => l.AlojamentoId == alojamento.Id);
        var linha = new LinhaCarrinho(alojamento.Id, quantidade);
        if (posicao >= 0)
            dados.Linhas[posicao] = linha;
        else
            dados.Linhas.Add(linha);

        await GuardarAsync();
        return ResultadoApi.Ok();
    }

    public async Task RemoverAsync(int alojamentoId)
    {
        await CarregarAsync();
        if (dados.Linhas.RemoveAll(l => l.AlojamentoId == alojamentoId) > 0)
            await GuardarAsync();
    }

    public async Task EsvaziarAsync()
    {
        await CarregarAsync();
        dados.Linhas.Clear();
        await GuardarAsync();
    }

    public async Task<ResultadoApi> MudarEstadiaAsync(DateOnly entrada, DateOnly saida, int hospedes)
    {
        await CarregarAsync();

        if (entrada < DateOnly.FromDateTime(DateTime.Today))
            return ResultadoApi.Falha("DATAS_INVALIDAS", "A data de entrada não pode ser no passado.");
        if (saida <= entrada)
            return ResultadoApi.Falha("DATAS_INVALIDAS", "A data de saída tem de ser depois da data de entrada.");
        if (saida.DayNumber - entrada.DayNumber > MaximoNoites)
            return ResultadoApi.Falha("DATAS_INVALIDAS", $"Uma reserva tem no máximo {MaximoNoites} noites.");
        if (hospedes is < 1 or > 100)
            return ResultadoApi.Falha("DADOS_INVALIDOS", "O número de hóspedes tem de estar entre 1 e 100.");

        dados.Entrada = entrada;
        dados.Saida = saida;
        dados.Hospedes = hospedes;
        await GuardarAsync();
        return ResultadoApi.Ok();
    }

    public async Task<ResultadoApi<CarrinhoDetalhe>> ObterDetalheAsync()
    {
        await CarregarAsync();
        if (dados.Linhas.Count == 0)
            return ResultadoApi<CarrinhoDetalhe>.Ok(new CarrinhoDetalhe([], []));

        // Os alojamentos, com os preços de agora.
        var resultado = await catalogo.ObterAlojamentosAsync();
        if (!resultado.Sucesso)
            return ResultadoApi<CarrinhoDetalhe>.Falha(resultado.Codigo!, resultado.Mensagem!);
        var alojamentos = resultado.Dados!.Where(a => a.ParaReserva).ToDictionary(a => a.Id);

        // O hotel desativou um alojamento desde que o cliente o escolheu: sai do carrinho, com um aviso.
        var avisos = new List<string>();
        if (dados.Linhas.RemoveAll(l => !alojamentos.ContainsKey(l.AlojamentoId)) > 0)
        {
            avisos.Add("Um alojamento do teu carrinho já não se pode reservar e foi retirado.");
            await GuardarAsync();
        }

        // As unidades livres de cada linha: um pedido por alojamento, todos ao mesmo tempo.
        var pedidos = dados.Linhas
            .Select(l => (Linha: l, Pedido: catalogo.ObterDisponibilidadeAsync(l.AlojamentoId, Entrada, Saida)))
            .ToList();
        await Task.WhenAll(pedidos.Select(p => p.Pedido));

        var itens = new List<ItemCarrinho>();
        foreach (var (linha, pedido) in pedidos)
        {
            var disponibilidade = pedido.Result;
            if (!disponibilidade.Sucesso)
                return ResultadoApi<CarrinhoDetalhe>.Falha(disponibilidade.Codigo!, disponibilidade.Mensagem!);
            itens.Add(new ItemCarrinho(alojamentos[linha.AlojamentoId], linha.Quantidade,
                disponibilidade.Dados!.UnidadesLivres, Noites));
        }
        return ResultadoApi<CarrinhoDetalhe>.Ok(new CarrinhoDetalhe(itens, avisos));
    }

    private async Task GuardarAsync()
    {
        await armazenamento.GuardarAsync(Chave, dados);
        Mudou?.Invoke();
    }
}
