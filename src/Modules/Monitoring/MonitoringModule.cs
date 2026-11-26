using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Monitoring;

/// <summary>
/// Punto de composición del módulo Monitoring: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class MonitoringModule
{
    public static IServiceCollection AddMonitoringModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
