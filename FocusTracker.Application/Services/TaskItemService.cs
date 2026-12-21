using AutoMapper;
using AutoMapper.QueryableExtensions;
using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Application.DTOs.TaskItem;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Enums;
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
            .OrderBy(t => t.Status)
            .ThenBy(t => t.SortOrder)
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
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetTaskDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var task = mapper.Map<TaskItem>(createTaskDto);
        task.UserId = userId;
        var lastSortOrder = await context.Tasks
            .Where(t => t.UserId == userId && t.Status == task.Status)
            .Select(t => (int?)t.SortOrder)
            .MaxAsync() ?? 0;
        task.SortOrder = lastSortOrder + 1;
        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetTaskDto>(task);
        return Result<GetTaskDto>.Success(dto);
    }

    public async Task<Result> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        if (taskId != updateTaskDto.Id)
            return Result.BadRequest(new Error("Validation", "Id does not match payload Id."));

        var task = await context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
        if (task is null)
            return Result.NotFound();

        task.Title = updateTaskDto.Title;
        task.Description = updateTaskDto.Description;
        task.Status = updateTaskDto.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteTaskAsync(int taskId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var task = await context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
        if (task is null)
            return Result.NotFound();

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto updateTaskDto)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var task = await context.Tasks
            .AsTracking()
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
        if (task is null)
            return Result.NotFound();

        
        task.UpdatedAt = DateTime.UtcNow;
        
        //STATUS CHNAGE
        var prevStatus = task.Status;
        var newStatus = updateTaskDto.Status;

        if (prevStatus == newStatus) return Result.Success();
            
        task.Status = newStatus;
        await context.SaveChangesAsync();

        //check for orher tasks in the column:
        var newColumn = await context.Tasks
            .Where(t => t.UserId == userId && t.Status == newStatus)
            .ToListAsync();
        task.SortOrder = newColumn.Count;

        Console.BackgroundColor = ConsoleColor.Blue;
        Console.WriteLine($"NEW COLUMN Existing tasks count: {newColumn.Count} ");
        Console.WriteLine(string.Join(", ", newColumn.Select(t => $"{t.Id}: {t.Title} (Order: {t.SortOrder})")));
        Console.ResetColor();

        //update tasks in prev column
        var previousColumn = await context.Tasks
            .Where(t => t.UserId == userId && t.Status == prevStatus)
            .OrderBy(t => t.SortOrder)
            .ToListAsync();

        foreach (var t in previousColumn)
        {
            t.SortOrder -= 1;
            if (t.SortOrder <= 0) t.SortOrder = 1;        
        }

        Console.BackgroundColor = ConsoleColor.Green;
        Console.WriteLine($"PREV COLUMN Existing tasks count: {previousColumn.Count} ");
        Console.WriteLine(string.Join(", ", previousColumn.Select(t => $"{t.Id}: {t.Title} (Order: {t.SortOrder})")));
        Console.ResetColor();


        Console.BackgroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"{task.Id}: {task.Title} (sort order: {task.SortOrder}): {task.Status}");
        Console.ResetColor();

        await context.SaveChangesAsync();
        return Result.Success();
    }


    public async Task<Result> UpdateTaskOrderAsync(int taskId, UpdateTaksOrderDto updateTaskDto)
    {
        var userId = userService.UserId;

        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var task = await context.Tasks
            .AsTracking()
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
            return Result.NotFound();

        var sameColumnTasks = await context.Tasks
            .Where(t => t.UserId == userId &&
                        t.Status == task.Status &&
                        t.Id != taskId)
            .ToListAsync();

        var prevOrder = task.SortOrder;
        var newOrder = updateTaskDto.SortOrder;
        var totalTaskCount = sameColumnTasks.Count + 1;

        if (newOrder < 1 || newOrder > totalTaskCount)
            return Result.BadRequest(
                new Error("Validation", $"Order must be between 1 and {totalTaskCount}."));

        Console.BackgroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"Column count : {totalTaskCount}");
        Console.ResetColor();

        if (newOrder < prevOrder)
        {
            foreach (var t in sameColumnTasks
                     .Where(t => t.SortOrder >= newOrder && t.SortOrder < prevOrder))
            {
               if (t.SortOrder <= sameColumnTasks.Count) t.SortOrder++;
            }
        }
        else
        {
            foreach (var t in sameColumnTasks
                     .Where(t => t.SortOrder > prevOrder && t.SortOrder <= newOrder))
            {
                t.SortOrder--;
            }
        }

        task.SortOrder = newOrder;

        await context.SaveChangesAsync();

        return Result.Success();
    }


    public async Task<bool> AreTasksCompletedAsync()
    {
        var tasks = await GetTasksAsync();

        var tasksCompleted = tasks.Value.All(t => t.Status == TaskStatusEnum.Completed);

        if (tasksCompleted) return true;
        else return false;
    }

}
