using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.CareerConfig;

/// <summary>
/// Punto de composición del módulo CareerConfig: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class CareerConfigModule
{
    public static IServiceCollection AddCareerConfigModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
