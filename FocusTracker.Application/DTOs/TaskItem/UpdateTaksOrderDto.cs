using FocusTracker.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.TaskItem;

public class UpdateTaksOrderDto
{
    [Required]
    public int SortOrder { get; set; }
    
    //[Required]
    //public TaskStatusEnum Status { get; set; }
}