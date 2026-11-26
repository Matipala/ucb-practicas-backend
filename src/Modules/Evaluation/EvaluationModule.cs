using Microsoft.Extensions.DependencyInjection;

namespace UCB.Practicas.Evaluation;

/// <summary>
/// Punto de composición del módulo Evaluation: aquí se registran sus servicios,
/// casos de uso e infraestructura. El host de la API solo invoca este método.
/// </summary>
public static class EvaluationModule
{
    public static IServiceCollection AddEvaluationModule(this IServiceCollection services)
    {
        // La implementación del módulo se incorpora en las siguientes etapas.
        return services;
    }
}
