using FocusTracker.Common.Enums;

namespace FocusTracker.Application.DTOs.TaskItem;

public record GetTasksDto(
    int Id,
    string Title,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    TaskStatusEnum Status,
    int SortOrder
);
