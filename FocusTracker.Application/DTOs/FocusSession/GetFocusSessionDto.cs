using FocusTracker.Common.Enums;

namespace FocusTracker.Application.DTOs.FocusSession;

public record GetFocusSessionDto(
    int Id,
    //int? TaskItemId,
    DateTime StartedAt,
    DateTime? EndedAt,
    int PlannedDurationMinutes,
    TimeSpan? ActualDuration,
    SessionStatusEnum Status
);
