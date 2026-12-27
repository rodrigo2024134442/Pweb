namespace RCLAPI.Servicos;

// Os favoritos, partilhados por toda a app: o ♡ de cada cartão, o contador do topo, a página Favoritos.
// Quando mudam, o evento Mudou avisa quem estiver a mostrar alguma coisa.
public interface IFavoritosEstado
{
    event Action? Mudou;

    // Quantos favoritos há (para o contador do topo).
    int Total { get; }

    // Lê os favoritos guardados. Pode ser chamado muitas vezes: só lê da primeira.
    Task CarregarAsync();

    bool EFavorito(int alojamentoId);

    // Marca ou desmarca. Devolve true se ficou favorito.
    Task<bool> AlternarAsync(int alojamentoId);
}
