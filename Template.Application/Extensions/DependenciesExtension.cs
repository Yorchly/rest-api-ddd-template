using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Template.Application.Mapper.Implementations;
using Template.Application.Mapper.Implementations.Configurations;
using Template.Application.Mapper.Interfaces;
using Template.Application.Mapper.Interfaces.Configurations;
using Template.Application.Services.Implementations;
using Template.Application.Services.Interfaces;

namespace Template.Application.Extensions;

public static class DependenciesExtension
{
    public static void AddApplicationDependencies(this IServiceCollection services)
    {
        // Mapper
        services.AddSingleton<IObjectMapperConfiguration, ObjectMapperConfiguration>();
        services.AddSingleton<IObjectMapper, ObjectMapper>();

        services.AddScoped<IWeatherForecastService, WeatherForecastService>();
    }
}
