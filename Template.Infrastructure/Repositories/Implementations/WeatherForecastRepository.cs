using Template.Domain.Models;
using Template.Infrastructure.Context;
using Template.Infrastructure.Repositories.Interfaces;
using Template.Shared.DataStructure.Filters;

namespace Template.Infrastructure.Repositories.Implementations;

public class WeatherForecastRepository :
    BaseRepository<WeatherForecast>,
    IWeatherForecastRepository
{
    public WeatherForecastRepository(
        AppDbContext context) : base(context, context.WeatherForecasts)
    {
    }

    protected override IQueryable<WeatherForecast> ApplyFilters(
        IQueryable<WeatherForecast> query, BaseFilters filters)
    {
        query = base.ApplyFilters(query, filters);

        var weatherForecastFilters = filters as WeatherForecastFilters;

        if (weatherForecastFilters!.TemperatureC is not null)
        {
            query = query.Where(
                w => w.TemperatureC == weatherForecastFilters.TemperatureC);
        }

        return query;
    }
}
