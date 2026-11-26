using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Internships;

/// <summary>
/// Punto de composición del módulo Internships: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class InternshipsModule
{
    public static IServiceCollection AddInternshipsModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
