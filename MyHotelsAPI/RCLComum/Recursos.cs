namespace RCLComum;

// Os caminhos de todas as imagens da app, num só sítio.
// As imagens estão em RCLComum/wwwroot/images; as apps veem-nas em "_content/RCLComum/images/...".
// Nenhum componente escreve um caminho à mão: usa Recursos.SemImagem, Recursos.Logotipo, ...
// Mudar um ficheiro de sítio é mudar uma linha aqui, e muda na Web, no Windows e no Android.
public static class Recursos
{
    // const: o valor fica fixo quando o programa é compilado.
    private const string Pasta = "_content/RCLComum/images/";

    // A imagem que aparece quando um hotel, uma categoria ou um alojamento não tem imagem.
    public const string SemImagem = Pasta + "sem-imagem.svg";

    // O logótipo branco (o que já está na raiz do wwwroot desde o passo 4.c do guia): na barra de topo e nos cartões "Todos".
    public const string Logotipo = "_content/RCLComum/logo-myhotels-branco.png";

    // Um ícone da pasta images/icons: "carrinho" → "_content/RCLComum/images/icons/carrinho.svg".
    // Quem o usa é o componente <Icone Nome="carrinho" />.
    public static string Icone(string nome) => $"{Pasta}icons/{nome}.svg";
}
