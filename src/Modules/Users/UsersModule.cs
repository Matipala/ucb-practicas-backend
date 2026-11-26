using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Users;

/// <summary>
/// Punto de composición del módulo Users: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
