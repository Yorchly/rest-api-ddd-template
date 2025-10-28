using Template.Application.DTOs.WeatherForecast;
using Template.Domain.Models;

namespace Template.Application.Services.Interfaces;

public interface IWeatherForecastService : 
    IBaseService<WeatherForecastRequest, WeatherForecastResponse, WeatherForecast>
{
}
