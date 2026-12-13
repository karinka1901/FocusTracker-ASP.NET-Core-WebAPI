namespace FocusTracker.Application.DTOs.Blueprint;

public record GetUserBlueprintDto(
    int Id,
    int DecorationId,
    string Name,
    DateTime UnlockedAt,
    bool IsPlaced
);
