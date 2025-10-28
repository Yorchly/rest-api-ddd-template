using Template.Presentation.Factories.Implementations;
using Template.Presentation.Factories.Interfaces;

namespace Template.Presentation.Extensions;

public static class DependenciesExtension
{
    public static void AddPresentationDependencies(this IServiceCollection services)
    {
        services.AddScoped<IProblemDetailsMapper, ProblemDetailsMapper>();
    }
}
