using Microsoft.AspNetCore.Identity;

namespace FocusTracker.Domain.Data;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    //weather
    public double? WeatherLatitude { get; set; }
    public double? WeatherLongitude { get; set; }
}
