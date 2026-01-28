using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;

namespace Ambev.DeveloperEvaluation.Common.HealthChecks;

/// <summary>
/// Extension methods for Health Checks configuration
/// </summary>
public static class HealthCheckExtensions
{
    /// <summary>
    /// Adds basic health checks to the application
    /// </summary>
    /// <param name="builder">The web application builder</param>
    /// <returns>The web application builder for chaining</returns>
    public static WebApplicationBuilder AddBasicHealthChecks(this WebApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks();
        return builder;
    }

    /// <summary>
    /// Maps basic health check endpoints to the application
    /// </summary>
    /// <param name="app">The web application</param>
    /// <returns>The web application for chaining</returns>
    public static WebApplication UseBasicHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health");
        return app;
    }
}