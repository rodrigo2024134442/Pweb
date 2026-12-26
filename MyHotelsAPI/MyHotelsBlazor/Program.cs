using MyHotelsBlazor.Components;
using RCLAPI;

var builder = WebApplication.CreateBuilder(args);

// 1. Serviços: o que o contentor sabe criar
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient para a RESTfulAPI: o endereço vem do AppConfig (RCLAPI)
builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
{
    client.BaseAddress = new Uri(AppConfig.ApiUrl);
    client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
});
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>()
    .CreateClient(AppConfig.ApiClientName));

var app = builder.Build();

// 2. Pipeline: por onde passa cada pedido HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLComum._Imports).Assembly,
        typeof(RCLAlojamentos._Imports).Assembly,
        typeof(RCLReservas._Imports).Assembly);

app.Run();
