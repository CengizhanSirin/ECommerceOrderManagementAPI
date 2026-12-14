using ECommerceOrderManagement.AdminPanel;
using ECommerceOrderManagement.AdminPanel.Services;
using ECommerceOrderManagement.AdminPanel.Services.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("wwwroot/appsettings.json içinde 'ApiBaseUrl' ayarı bulunamadı.");

var apiBaseAddress = new Uri(apiBaseUrl);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddSingleton<TokenStorage>();
builder.Services.AddSingleton<AdminAuthenticationStateProvider>();
builder.Services.AddSingleton<AuthenticationStateProvider>(serviceProvider =>
    serviceProvider.GetRequiredService<AdminAuthenticationStateProvider>());
builder.Services.AddSingleton<AuthService>();
builder.Services.AddTransient<AuthorizationMessageHandler>();


builder.Services.AddHttpClient(AuthService.HttpClientName, client => client.BaseAddress = apiBaseAddress);
builder.Services.AddHttpClient(ApiClient.HttpClientName, client => client.BaseAddress = apiBaseAddress)
    .AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<CouponService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<NotificationState>();

await builder.Build().RunAsync();