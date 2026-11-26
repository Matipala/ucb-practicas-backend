using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Careers;

/// <summary>
/// Punto de composición del módulo Careers: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class CareersModule
{
    public static IServiceCollection AddCareersModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
