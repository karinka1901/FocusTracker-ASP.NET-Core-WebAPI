using FocusTracker.Application.Contracts;

using FocusTracker.Application.DTOs.Weather;
using FocusTracker.Application.ExternalModels.Weather;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Application.Services;

public class WeatherService(HttpClient httpClient, FocusTrackerDbContext context, IUserService userService) : IWeatherService
{

    public async Task<Result<WeatherDto>> GetCurrentWeatherAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<WeatherDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //retrieve coordinates from user table
        var coordinates = await context.Users
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.WeatherLatitude,
                u.WeatherLongitude
            })
            .FirstOrDefaultAsync();

        if (coordinates is null || coordinates.WeatherLatitude is null || coordinates.WeatherLongitude is null)
            return Result<WeatherDto>.Failure(new Error(ErrorCodes.Validation, "Weather location has not been selected."));

        //Build API URL
        var url = $"https://api.open-meteo.com/v1/forecast" +
                  $"?latitude={coordinates.WeatherLatitude}" +
                  $"&longitude={coordinates.WeatherLongitude}" +
                  $"&current=weather_code,is_day";

        //Request weather data
        var response = await httpClient.GetFromJsonAsync<OpenMeteoResponse>(url);

        if (response?.Current is null)
            return Result<WeatherDto>.Failure(
                new Error(ErrorCodes.Validation, "Unable to retrieve weather data."));

        //Convert weather code into condition
        var condition = GetWeatherCondition(response.Current.WeatherCode);

        return Result<WeatherDto>.Success(new WeatherDto
        {
            Condition = condition,
            IsDay = response.Current.IsDay == 1
        });
    }

    private string GetWeatherCondition(int weatherCode)
    {
        return weatherCode switch
        {
            0 => "Clear",
            1 => "MostlyClear",
            2 => "PartlyCloudy",
            3 => "Cloudy",
            45 or 48 => "Fog",
            51 or 53 or 55 => "Drizzle",
            56 or 57 => "FreezingDrizzle",
            61 or 63 or 65 => "Rain",
            66 or 67 => "FreezingRain",
            71 or 73 or 75 or 77 => "Snow",
            80 or 81 or 82 => "Rain",
            85 or 86 => "Snow",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Unknown"
        };
    }
}