namespace FocusTracker.Domain.Data;

public class FocusSession
{
    public int Id { get; set; } //PK

    public required string UserId { get; set; } //FK
    public ApplicationUser? User { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }
    public int DurationMinutes { get; set; }

    public bool IsCompleted { get; set; }

    public int? TaskItemId { get; set; }
    public TaskItem? TaskItem { get; set; }

}