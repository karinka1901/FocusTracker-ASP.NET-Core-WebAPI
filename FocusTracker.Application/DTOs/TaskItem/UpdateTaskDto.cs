using System.ComponentModel.DataAnnotations;

namespace FocusTracker.Application.DTOs.TaskItem;

public class UpdateTaskDto : CreateTaskDto
{
    [Required]
    public int Id { get; set; }
    //public int SortOrder { get; set; }
}
