using FocusTracker.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.TaskItem;

public class UpdateTaskStatusDto
{
    [Required]
    public TaskStatusEnum Status { get; set; }
}