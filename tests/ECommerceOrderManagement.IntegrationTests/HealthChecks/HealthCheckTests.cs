using ECommerceOrderManagement.API.Common.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Net;

namespace ECommerceOrderManagement.IntegrationTests.HealthChecks;

public sealed class HealthCheckTests
{
    private static async Task<WebApplication> CreateAppAsync(Action<IHealthChecksBuilder> configureChecks)
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        configureChecks(builder.Services.AddHealthChecks());

        var app = builder.Build();

        app.MapHealthChecksExt();

        await app.StartAsync();

        return app;
    }

    [Fact]
    public async Task Health_ShouldReturn503AndShowFailingCheck_WhenOneCheckIsUnhealthy()
    {
        // Arrange
        await using var app = await CreateAppAsync(checks => checks
            .AddCheck("application-database", () => HealthCheckResult.Healthy())
            .AddCheck("rabbitmq", () => HealthCheckResult.Unhealthy()));

        // Act
        var response = await app.GetTestClient().GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Contains("\"name\":\"rabbitmq\",\"status\":\"Unhealthy\"", body);
    }

    [Fact]
    public async Task Health_ShouldNotExposeExceptionDetails_WhenCheckFails()
    {
        // Arrange
        var sensitiveException = new InvalidOperationException("Server=prod-sql;Password=SuperSecret123");

        await using var app = await CreateAppAsync(checks => checks
            .AddCheck("application-database", () => HealthCheckResult.Unhealthy("Database is unreachable.", sensitiveException)));

        // Act
        var response = await app.GetTestClient().GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.DoesNotContain("SuperSecret123", body);
        Assert.DoesNotContain("prod-sql", body);
        Assert.DoesNotContain("Database is unreachable", body);
    }
}