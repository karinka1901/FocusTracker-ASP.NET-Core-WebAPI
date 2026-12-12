using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.TaskItem;
using FocusTracker.Common.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.Data.SqlClient.Internal.SqlClientEventSource;

namespace FocusTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskItemsController(ITaskItemService taskItemService) : BaseApiController
    {
        [HttpGet("tasks")]
        public async Task<ActionResult<IEnumerable<GetTasksDto>>> GetTasks()
        {
            var result = await taskItemService.GetTasksAsync();

            return ToActionResult(result);
        }

        [HttpGet("{taskId:int}")]
        public async Task<ActionResult<GetTaskDto>> GetTask([FromRoute]int taskId)
        {
            var result = await taskItemService.GetTaskAsync(taskId);

            return ToActionResult(result);
        }

        [HttpPost]
        public async Task<ActionResult<GetTaskDto>> PostTask(CreateTaskDto createTaskDto)
        {
            var result = await taskItemService.CreateTaskAsync(createTaskDto);

            return CreatedAtAction(nameof(GetTask), new { taskId = result.Value!.Id },result.Value); 
        }

        [HttpPut("{taskId:int}")]
        public async Task<ActionResult> PutTask([FromRoute] int taskId, [FromBody] UpdateTaskDto dto)
        {
            var result = await taskItemService.UpdateTaskAsync(taskId, dto);
            return ToActionResult(result);
        }

        [HttpDelete("{taskId:int}")]
        public async Task<ActionResult> DeleteTask(int taskId)
        {
            var result = await taskItemService.DeleteTaskAsync(taskId);
            return ToActionResult(result);
        }

        [HttpPatch("{taskId:int}/status")]
        public async Task<ActionResult> UpdateTaskStatus([FromRoute] int taskId, [FromBody]UpdateTaskStatusDto dto)
        {
            var result = await taskItemService.UpdateTaskStatusAsync(taskId, dto);

            return ToActionResult(result);
        }

    }
}
