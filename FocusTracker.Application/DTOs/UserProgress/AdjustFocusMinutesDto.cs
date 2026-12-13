using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.UserProgress;

public class AdjustFocusMinutesDto
{
    [Range(1, 10000)]
    public int Minutes { get; set; }
}