namespace FocusTracker.Application.DTOs.Decorations;

public record GetDecorationDto(
    int Id,
    string Name,
    string? Description,
    int PriceInFocusMinutes,
    string ImageUrl
);
