using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Identity;

/// <summary>
/// Punto de composición del módulo Identity: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
