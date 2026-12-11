namespace FocusTracker.Application.DTOs.FocusSession;

public record GetFocusSessionDto(
    int Id,
    int? TaskItemId,
    DateTime StartedAt,
    DateTime? EndedAt,
    int DurationMinutes,
    bool IsCompleted
);
