using FocusTracker.Common.Enums;

namespace FocusTracker.Application.DTOs.TaskItem;

public record GetTaskDto(
    int Id,
    string Title,
    string? Description,
    DateTime CreatedAt,
    TaskStatusEnum Status
);
