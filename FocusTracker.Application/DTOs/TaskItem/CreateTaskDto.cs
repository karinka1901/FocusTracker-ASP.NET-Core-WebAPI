using FocusTracker.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.TaskItem;

public class CreateTaskDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatusEnum Status { get; set; } = TaskStatusEnum.ToDo;
}
