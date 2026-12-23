using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Massive.HttpClients.Registrars;
using Soenneker.Massive.OpenApiClientUtil.Abstract;

namespace Soenneker.Massive.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class MassiveOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="MassiveOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddMassiveOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddMassiveOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IMassiveOpenApiClientUtil, MassiveOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="MassiveOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddMassiveOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddMassiveOpenApiHttpClientAsSingleton()
                .TryAddScoped<IMassiveOpenApiClientUtil, MassiveOpenApiClientUtil>();

        return services;
    }
}
