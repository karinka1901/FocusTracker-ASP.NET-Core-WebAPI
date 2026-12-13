namespace FocusTracker.Application.DTOs.Blueprint;

public record GetBlueprintDto(
    int Id,
    string Name,
    string? Description,
    int PriceInFocusMinutes,
    string ImageUrl
);
