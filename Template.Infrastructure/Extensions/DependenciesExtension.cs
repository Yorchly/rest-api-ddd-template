using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Template.Infrastructure.Context;
using Template.Infrastructure.Repositories.Implementations;
using Template.Infrastructure.Repositories.Interfaces;
using Template.Infrastructure.UoW.Interfaces;
using Template.Infrastructure.UoW.Implementations;
using Template.Infrastructure.Exceptions;

namespace Template.Infrastructure.Extensions;

public static class DependenciesExtension
{
    public static void AddInfrastructureDependencies(
        this IServiceCollection services,
        string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InfrastructureException(
                "Connection string is null or empty");
        }

        // This have to be changed in order to add
        // the real database that you are going to work with.
        services.AddDbContext<AppDbContext>(
            options => options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // This have been made for testing purpose, remove it.
        services.AddScoped<IWeatherForecastRepository, WeatherForecastRepository>();
    }
}
