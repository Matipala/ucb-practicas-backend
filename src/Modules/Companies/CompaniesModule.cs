using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Companies;

/// <summary>
/// Punto de composición del módulo Companies: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class CompaniesModule
{
    public static IServiceCollection AddCompaniesModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
