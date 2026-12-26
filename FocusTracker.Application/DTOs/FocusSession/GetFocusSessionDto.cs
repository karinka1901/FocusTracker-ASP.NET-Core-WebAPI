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
    int? EarnedMinutes,
    int? BlueprintId
);

//public class GetFocusSessionDto
//{
//    public int Id { get; set; }
//    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
//    public DateTime? EndedAt { get; set; }
//    public int PlannedDurationMinutes { get; set; }
//    public TimeSpan? ActualDuration { get; set; }
//    public SessionStatusEnum Status { get; set; }
//    public int? EarnedMinutes { get; set; }

//}


