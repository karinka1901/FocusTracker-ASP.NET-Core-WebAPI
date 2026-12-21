using FocusTracker.Application.DTOs.TaskItem;
using FocusTracker.Common.Results;

namespace FocusTracker.Application.Contracts;

public interface ITaskItemService
{
    Task<Result<GetTaskDto>> CreateTaskAsync(CreateTaskDto createTaskDto);
    Task<Result> DeleteTaskAsync(int taskId);
    Task<Result<GetTaskDto>> GetTaskAsync(int taskId);
    Task<Result<IEnumerable<GetTasksDto>>> GetTasksAsync();
    Task<bool> AreTasksCompletedAsync();
    Task<Result> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto);
    Task<Result> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto updateTaskDto);
    Task<Result> UpdateTaskOrderAsync(int taskId, UpdateTaksOrderDto updateTaskDto);
}
