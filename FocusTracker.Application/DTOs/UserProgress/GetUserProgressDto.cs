namespace FocusTracker.Application.DTOs.UserProgress;

public record GetUserProgressDto(
    int XP,
    int Level,
    int Coins
    );