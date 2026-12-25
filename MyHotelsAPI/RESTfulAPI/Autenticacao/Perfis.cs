namespace RESTfulAPI.Autenticacao;

// Os perfis (roles) que a Gestão de Hotéis cria no arranque (Data/Perfis.cs e Inicializacao.cs de lá).
// Escritos num só sítio: [Authorize(Roles = Perfis.Gestao)] em vez de "Admin,Funcionario" à mão.
public static class Perfis
{
    public const string Admin = "Admin";
    public const string Funcionario = "Funcionario";
    public const string Cliente = "Cliente";

    // No [Authorize], a vírgula quer dizer "OU": basta ter um dos perfis.
    public const string Gestao = Admin + "," + Funcionario;
}
