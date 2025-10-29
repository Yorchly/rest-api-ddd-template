using Template.Presentation.Mappers.Implementations;
using Template.Presentation.Mappers.Interfaces;

namespace Template.Presentation.Extensions;

public static class DependenciesExtension
{
    public static void AddPresentationDependencies(this IServiceCollection services)
    {
        services.AddScoped<IProblemDetailsMapper, ProblemDetailsMapper>();
    }
}
