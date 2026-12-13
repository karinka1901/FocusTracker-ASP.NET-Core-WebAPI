using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.Blueprint;

public class CreateBlueprintDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int RequiredMinutes { get; set; }

    public string? ImageUrl { get; set; }
}