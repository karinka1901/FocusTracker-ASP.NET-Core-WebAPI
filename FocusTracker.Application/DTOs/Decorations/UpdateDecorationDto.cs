using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.Decorations;

public class UpdateDecorationDto
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int? RequiredMinutes { get; set; }

    [Url]
    public string? ImageUrl { get; set; }
}