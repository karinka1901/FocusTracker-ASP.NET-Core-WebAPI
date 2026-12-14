namespace FocusTracker.Application.DTOs.Blueprint;

public record GetUserBlueprintDto(
    int Id,
    int BlueprintId,
    string Name,
    DateTime UnlockedAt
);
