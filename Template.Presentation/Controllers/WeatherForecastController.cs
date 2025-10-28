using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using Template.Application.DTOs.WeatherForecast;
using Template.Application.Services.Interfaces;
using Template.Domain.Models;
using Template.Presentation.Factories.Implementations;
using Template.Shared.DataStructure.Filters;
using Template.Shared.DataStructure.Pagination;

namespace Template.Presentation.Controllers
{
    [ApiVersion("1")]
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : 
        CrudControllerBase<
            WeatherForecastRequest, 
            WeatherForecastResponse, 
            WeatherForecast, 
            WeatherForecastFilters>
    {
        public WeatherForecastController(
            IWeatherForecastService service,
            IProblemDetailsMapper problemDetailMapper) : 
            base(service, problemDetailMapper) { }
    }
}
