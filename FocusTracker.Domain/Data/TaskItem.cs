using FocusTracker.Common.Enums;

namespace FocusTracker.Domain.Data;

public class TaskItem
{
    public int Id { get; set; }

    public required string UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsCompleted { get; set; }
    public TaskStatusEnum Status { get; set; } = TaskStatusEnum.ToDo;
}