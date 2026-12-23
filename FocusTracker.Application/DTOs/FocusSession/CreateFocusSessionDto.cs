using FocusTracker.Domain;
using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.FocusSession;

public class CreateFocusSessionDto
{
    [Required]
    [Range(1, 180)]
    public int PlannedDurationMinutes { get; set; }
    public int? BlueprintId { get; set; }
    public string? TabId { get; set; }

    //public int? TaskItemId { get; set; }

}
