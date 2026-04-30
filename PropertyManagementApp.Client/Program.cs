using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using PropertyManagementApp.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// UI services
builder.Services.AddMudServices();

// Token storage
builder.Services.AddScoped<TokenStore>();

// JWT handler
builder.Services.AddTransient<JwtAuthorizationMessageHandler>();

// Named HttpClient with auth handler
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7097/");
})
.AddHttpMessageHandler<JwtAuthorizationMessageHandler>();

// OPTIONAL: default HttpClient for convenience (still uses same pipeline)
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("ApiClient"));

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

await builder.Build().RunAsync();