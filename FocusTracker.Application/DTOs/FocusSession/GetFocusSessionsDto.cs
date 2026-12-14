using FocusTracker.Common.Enums;

namespace FocusTracker.Application.DTOs.FocusSession;

public record GetFocusSessionsDto(
    int Id,
    //int? TaskItemId,
    int PlannedDurationMinutes,
    TimeSpan? ActualDuration,
    SessionStatusEnum Status,
    int? EarnedMinutes
);
