namespace GestaoHoteis;

// Os textos fixos da aplicação, num só sítio: nome da cadeia, morada e contactos.
// A classe é static: não se criam objetos dela, usa-se diretamente, como em
// AppConfig.tituloHomePage (numa página Razor: @AppConfig.tituloHomePage).
// Está no namespace GestaoHoteis, a raiz do projeto, que o _Imports.razor já inclui.
public static class AppConfig
{
    // O nome da cadeia. Aparece no topo do menu.
    public static readonly string tituloHomePage = "MyHotels";

    // O nome desta aplicação, ao lado do nome da cadeia.
    public static readonly string subtituloHomePage = "Gestão de Alojamentos";

    // A morada da sede, mostrada na página Sobre.
    public static readonly string enderecoHome = "Rua Pedro Nunes, Quinta da Nora, 3030-199 Coimbra, Portugal";

    // O email de contacto.
    public static readonly string mail = "geral@myhotels.pt";

    // O telefone de contacto.
    public static readonly string telefone = "239000000";
}