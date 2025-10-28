namespace Template.Application.DTOs.WeatherForecast;

public class WeatherForecastResponse : BaseResponse
{
    public DateOnly Date { get; set; }

    public int TemperatureC { get; set; }

    public int TemperatureF {  get; set; }

    public string? Summary { get; set; }
}
