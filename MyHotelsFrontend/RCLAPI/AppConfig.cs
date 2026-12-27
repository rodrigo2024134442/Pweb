namespace RCLAPI;

// A configuração da app MyHotels (frontend), num só sítio.
// As duas apps (MyHotelsMAUI e MyHotelsBlazor) leem daqui.
public static class AppConfig
{
    // Onde está a RESTfulAPI?
    //   false = localhost: só no PC (Web e Windows Machine). É o mais simples.
    //   true  = Dev Tunnel: funciona em todo o lado, também no emulador Android e no telemóvel.
    public const bool UsarTunel = false;

    // localhost: a porta https do Properties/launchSettings.json da RESTfulAPI (linha applicationUrl)
    public const string ApiUrlLocal = "https://localhost:7046/";

    // Dev Tunnel: o URL do vosso túnel, SEM o /swagger e COM a / no fim
    public const string ApiUrlTunel = "https://zt2vg10m-7046.uks1.devtunnels.ms/";

    // O endereço que as apps usam (não mexer: muda com o UsarTunel)
    public static string ApiUrl => UsarTunel ? ApiUrlTunel : ApiUrlLocal;

    // Nome do HttpClient que fala com a API (Program.cs e MauiProgram.cs)
    public const string ApiClientName = "RESTfulAPI";

    // Header que salta a página de aviso do Dev Tunnel; em localhost não faz nada
    public const string DevTunnelHeader = "X-Tunnel-Skip-AntiPhishing-Page";
}
