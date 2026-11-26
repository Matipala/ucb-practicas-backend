using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Analytics;

/// <summary>
/// Punto de composición del módulo Analytics: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class AnalyticsModule
{
    public static IServiceCollection AddAnalyticsModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
