namespace ECommerceOrderManagement.API.Common.Extensions;

public static class CorsExtensions
{
    private const string AdminPanelPolicyName = "AdminPanel";

    public static IServiceCollection AddCorsExt(this IServiceCollection services, IConfiguration configuration)
    {

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(AdminPanelPolicyName, builder =>
            {
                builder.WithOrigins(allowedOrigins)
                       .AllowAnyHeader()
                       .AllowAnyMethod();
            });
        });
        return services;
    }

    public static IApplicationBuilder UseCorsExt(this IApplicationBuilder app)
    {
        app.UseCors(AdminPanelPolicyName);
        return app;
    }
}