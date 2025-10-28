using Template.Application.DTOs.WeatherForecast;
using Template.Application.Mapper.Interfaces;
using Template.Application.Services.Interfaces;
using Template.Domain.Models;
using Template.Infrastructure.UoW.Interfaces;

namespace Template.Application.Services.Implementations;

public class WeatherForecastService :
    BaseService<WeatherForecastRequest, WeatherForecastResponse, WeatherForecast>,
    IWeatherForecastService
{
    public WeatherForecastService(
        IUnitOfWork unitOfWork, IObjectMapper mapper) : 
        base(unitOfWork, mapper)
    {
    }
}
