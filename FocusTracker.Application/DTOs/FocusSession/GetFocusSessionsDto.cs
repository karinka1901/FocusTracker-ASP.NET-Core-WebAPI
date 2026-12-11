namespace FocusTracker.Application.DTOs.FocusSession;

public record GetFocusSessionsDto(
    int Id,
    int? TaskItemId,
    int DurationMinutes,
    bool IsCompleted
);
