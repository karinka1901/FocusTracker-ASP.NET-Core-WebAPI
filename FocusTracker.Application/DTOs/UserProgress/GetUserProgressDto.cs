namespace FocusTracker.Application.DTOs.UserProgress;

public record GetUserProgressDto(
    int FocusMinutes,
    int TotalFocusMinutesEarned
);
