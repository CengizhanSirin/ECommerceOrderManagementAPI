using ECommerceOrderManagement.API.Common.Exceptions;
using ECommerceOrderManagement.API.Common.Extensions;
using ECommerceOrderManagement.Application.DependencyInjection;
using ECommerceOrderManagement.Infrastructure.DependencyInjection;
using ECommerceOrderManagement.Persistence.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddApplication().AddSwaggerGenExt();

builder.Services.AddPersistence(builder.Configuration);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddCorsExt(builder.Configuration);

builder.Services.AddRateLimitingExt();

var app = builder.Build();

if (builder.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    await app.Services.ApplyPersistenceMigrationsAsync();
    await app.Services.ApplyIdentityMigrationsAsync();
}

await app.Services.SeedAdminUserAsync();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerExt();
}

app.UseHttpsRedirection();

app.UseCorsExt();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecksExt();

app.Run();