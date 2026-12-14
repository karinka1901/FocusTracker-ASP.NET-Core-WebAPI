using FocusTracker.Common.Enums;
using FocusTracker.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Application.DTOs.FocusSession;

public record GetFocusSessionDto(
    int Id,
    DateTime StartedAt,
    DateTime? EndedAt,
    int PlannedDurationMinutes,
    TimeSpan? ActualDuration,
    SessionStatusEnum Status,
    int? EarnedMinutes
);


