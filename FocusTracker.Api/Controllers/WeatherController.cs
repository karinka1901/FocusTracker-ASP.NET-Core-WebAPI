using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Weather;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController(IWeatherService weatherService) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<WeatherDto>> GetWeather()
        {
            var result = await weatherService.GetCurrentWeatherAsync();
            return ToActionResult(result);
        }
    }
}
