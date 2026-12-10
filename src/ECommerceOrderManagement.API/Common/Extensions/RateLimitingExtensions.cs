using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace ECommerceOrderManagement.API.Common.Extensions;

public static class RateLimitingExtensions
{
    public const string LoginPolicy = "login";
    public const string AuthPolicy = "auth";

    public static IServiceCollection AddRateLimitingExt(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // Login: aynı IP'den dakikada en fazla 5 istek.
            options.AddPolicy(LoginPolicy, httpContext => CreateFixedWindowLimiter(httpContext, permitLimit: 5));

            // Register ve refresh: daha gevşek sınır (panel token'ı otomatik yenilediği için refresh daha sık çağrılabilir).
            options.AddPolicy(AuthPolicy, httpContext => CreateFixedWindowLimiter(httpContext, permitLimit: 20));

            options.OnRejected = WriteTooManyRequestsResponseAsync;
        });

        return services;
    }


    // Fixed window: zamanı 1 dakikalık pencerelere böler; her pencerede en fazla permitLimit istek kabul edilir.
    // Partition key = istemci IP'si, yani her IP'nin kendi sayacı vardır.
    // Not: API bir reverse proxy (nginx, load balancer) arkasında çalışırsa gerçek IP için ForwardedHeaders ayarı gerekir.
    private static RateLimitPartition<string> CreateFixedWindowLimiter(HttpContext httpContext, int permitLimit)
    {
        var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(clientIp, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitLimit,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
    }


    private static async ValueTask WriteTooManyRequestsResponseAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var response = context.HttpContext.Response;

        response.StatusCode = StatusCodes.Status429TooManyRequests;

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        }

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "Auth.TooManyRequests",
            Detail = "Too many requests. Please wait a minute and try again."
        };

        await response.WriteAsJsonAsync(problemDetails, cancellationToken);
    }
}