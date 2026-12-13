using FocusTracker.Application.DTOs.Weather;
using FocusTracker.Common.Results;

namespace FocusTracker.Application.Contracts;

public interface IWeatherService
{
    Task<Result<WeatherDto>> GetCurrentWeatherAsync();
}