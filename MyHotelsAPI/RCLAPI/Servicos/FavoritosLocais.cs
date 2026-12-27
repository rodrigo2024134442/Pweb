namespace RCLAPI.Servicos;

// Os favoritos guardam-se no dispositivo (localStorage): só os ids.
// Na ficha 8 passam para a conta de quem entra; aqui não, porque o enunciado não pede favoritos
// (só aparecem nas figuras) e guardá-los na conta obrigava a uma tabela nova.
public class FavoritosLocais(IArmazenamentoLocal armazenamento) : IFavoritosEstado
{
    private const string Chave = "myhotels.favoritos";

    // HashSet: uma coleção sem repetidos, rápida a responder "este id está lá?".
    private HashSet<int> ids = [];

    // A leitura do localStorage, feita uma só vez (as chamadas seguintes esperam pela mesma).
    private Task? carregamento;

    public event Action? Mudou;

    public int Total => ids.Count;

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        ids = await armazenamento.LerAsync<HashSet<int>>(Chave) ?? [];
        Mudou?.Invoke();
    }

    public bool EFavorito(int alojamentoId) => ids.Contains(alojamentoId);

    public async Task<bool> AlternarAsync(int alojamentoId)
    {
        await CarregarAsync();

        // Remove devolve false se não estava lá: nesse caso, acrescenta.
        var ficouFavorito = !ids.Remove(alojamentoId);
        if (ficouFavorito)
            ids.Add(alojamentoId);

        await armazenamento.GuardarAsync(Chave, ids);
        Mudou?.Invoke();
        return ficouFavorito;
    }
}
