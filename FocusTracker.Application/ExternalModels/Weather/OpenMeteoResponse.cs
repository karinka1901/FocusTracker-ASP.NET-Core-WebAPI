using System.Text.Json.Serialization;

namespace FocusTracker.Application.ExternalModels.Weather
{
    public class OpenMeteoResponse
    {
        [JsonPropertyName("weather_code")]
        public CurrentWeather? Current { get; set; }
    }
}
