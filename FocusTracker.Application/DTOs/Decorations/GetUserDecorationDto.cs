namespace FocusTracker.Application.DTOs.Decorations;

public record GetUserDecorationDto(
    int Id,
    int DecorationId,
    string Name,
    DateTime UnlockedAt,
    bool IsPlaced
);
