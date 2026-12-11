using AutoMapper;
using AutoMapper.QueryableExtensions;
using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.TaskItem;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FocusTracker.Application.Services;

public class TaskItemService(FocusTrackerDbContext context, IMapper mapper, IUserService userService) : ITaskItemService
{
    public async Task<Result<IEnumerable<GetTasksDto>>> GetTasksAsync()
    {
        var userId = userService.UserId;
        
        var tasks = await context.Tasks
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ProjectTo<GetTasksDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        return Result<IEnumerable<GetTasksDto>>.Success(tasks);

    }

    public async Task<Result<GetTaskDto>> GetTaskAsync(int taskId)
    {
        var userId = userService.UserId;

        var task = await context.Tasks
            .Where(t => t.UserId == userId && t.Id == taskId)
            .ProjectTo<GetTaskDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (task is null)
            return Result<GetTaskDto>.NotFound();

        return Result<GetTaskDto>.Success(task);
    }

    public async Task<Result<GetTaskDto>> CreateTaskAsync(CreateTaskDto createTaskDto)
    {
        var userId = userService.UserId;
        var user = await context.Users.
            Where(u => u.Id == userId).FirstOrDefaultAsync();
        if (user is null)
            return Result<GetTaskDto>.NotFound();

        var task = mapper.Map<TaskItem>(createTaskDto);
        task.UserId = userId;
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetTaskDto>(task);
        return Result<GetTaskDto>.Success(dto);
    }

    public async Task<Result> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto)
    {
        var userId = userService.UserId;

        if (taskId != updateTaskDto.Id)
            return Result.BadRequest(new Error("Validation", "Id does not match payload Id."));

        var task = await context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
        if (task is null)
            return Result.NotFound();

        task.Title = updateTaskDto.Title;
        task.Description = updateTaskDto.Description;
        task.Status = updateTaskDto.Status;

        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteTaskAsync(int taskId)
    {
        var userId = userService.UserId;
        var task = await context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
        if (task is null)
            return Result.NotFound();

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();

        return Result.Success();
    }

}
