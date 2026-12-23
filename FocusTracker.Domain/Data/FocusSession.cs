using FocusTracker.Common.Enums;

namespace FocusTracker.Domain.Data;

public class FocusSession
{
    public int Id { get; set; } //PK

    public required string UserId { get; set; } //FK
    public ApplicationUser? User { get; set; }

    public int? BlueprintId { get; set; }
    public Blueprint? Blueprint { get; set; }
    public BuiltItem? BuiltItem { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }

    public int PlannedDurationMinutes { get; set; }
    public TimeSpan? ActualDuration { get; set; }

    public SessionStatusEnum Status { get; set; } = SessionStatusEnum.Active;

    public int? EarnedMinutes { get; set; }

    public string? TabId { get; set; }


}