using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Documents;

/// <summary>
/// Punto de composición del módulo Documents: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class DocumentsModule
{
    public static IServiceCollection AddDocumentsModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
