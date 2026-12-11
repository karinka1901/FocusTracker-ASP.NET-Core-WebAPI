using FocusTracker.Common.Enums;

namespace FocusTracker.Application.DTOs.TaskItem;

public record GetTasksDto(
    int Id,
    string Title,
    TaskStatusEnum Status
);
