using System.Text.Json.Serialization;

namespace FocusTracker.Application.ExternalModels.Weather
{
    public class CurrentWeather
    {
        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }

        [JsonPropertyName("is_day")]
        public int IsDay { get; set; }
    }
}
