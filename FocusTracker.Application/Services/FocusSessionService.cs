using AutoMapper;
using AutoMapper.QueryableExtensions;
using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Application.DTOs.TaskItem;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Enums;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace FocusTracker.Application.Services;

public class FocusSessionService(FocusTrackerDbContext context, IMapper mapper, IUserService userService, ITaskItemService taskService) : IFocusSessionService
{
    #region GET SESSION
    public async Task<Result<GetFocusSessionDto>> GetFocusSessionAsync(int sessionId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var session = await context.FocusSessions
            .Where(s => s.UserId == userId && s.Id == sessionId)
            .ProjectTo<GetFocusSessionDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (session is null)
            return Result<GetFocusSessionDto>.NotFound();

        return Result<GetFocusSessionDto>.Success(session);
    }

    public async Task<Result<IEnumerable<GetFocusSessionsDto>>> GetFocusSessionsAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<IEnumerable<GetFocusSessionsDto>>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var sessions = await context.FocusSessions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartedAt)
            .ProjectTo<GetFocusSessionsDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        if (sessions is null)
            return Result<IEnumerable<GetFocusSessionsDto>>.NotFound();

        return Result<IEnumerable<GetFocusSessionsDto>>.Success(sessions);
    }

    public async Task<Result<GetFocusSessionDto>> GetActiveSessiionAsync(string tabId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var activeSession = await context.FocusSessions
            .Where(s => s.UserId == userId && s.EndedAt == null)
            //.ProjectTo<GetFocusSessionDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (activeSession is null)
            return Result<GetFocusSessionDto>.Success(null);

        if(string.IsNullOrWhiteSpace(tabId)) return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.Validation, "TabId is missing."));

        //if tab id doesnt mathc (tab was closed) abandon the session
        if (activeSession.TabId != tabId)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("session abandoned, tab was closed");
            Console.ResetColor();
            activeSession.EndedAt = DateTime.UtcNow;
            activeSession.Status = SessionStatusEnum.Abandoned;
            var actualDuration = activeSession.EndedAt - activeSession.StartedAt;
            activeSession.ActualDuration = actualDuration;
            activeSession.EarnedMinutes = 0;

            //create damaged item
            var userBlueprint = await context.UserBlueprints
                    .FirstOrDefaultAsync(ub => ub.BlueprintId == activeSession.BlueprintId && ub.UserId == userId);
            if (userBlueprint is not null && activeSession.BlueprintId.HasValue)
            {
                var builtItem = new BuiltItem
                {
                    UserBlueprintId = userBlueprint.Id,
                    CompletedAt = DateTime.UtcNow,
                    ItemStatus = ItemStatus.Damaged,
                    IsPlaced = false
                };

                context.BuiltItems.Add(builtItem);
            }

            await context.SaveChangesAsync();
            return Result<GetFocusSessionDto>.Success(null);
        }

        activeSession.StartedAt = DateTime.SpecifyKind(activeSession.StartedAt, DateTimeKind.Utc);
        var dto = mapper.Map<GetFocusSessionDto>(activeSession);
        Console.BackgroundColor = ConsoleColor.Green;
        Console.WriteLine("session restored, page was refreshed");
        Console.ResetColor();

        return Result<GetFocusSessionDto>.Success(dto);
    }
    #endregion


    #region CREATE SESSION
    public async Task<Result<GetFocusSessionDto>> CreateSessionAsync(CreateFocusSessionDto createDto)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var hasActiveSession = await context.FocusSessions
            .AnyAsync(s => s.UserId == userId && s.EndedAt == null);

        if (hasActiveSession)
            return Result<GetFocusSessionDto>.BadRequest(
                new Error(ErrorCodes.BadRequest, "You already have an active focus session."));

        if (createDto.BlueprintId.HasValue)
        {
            var ownsBlueprint = await context.UserBlueprints
                .AnyAsync(ub => ub.BlueprintId == createDto.BlueprintId.Value && ub.UserId == userId);

            if (!ownsBlueprint)
                return Result<GetFocusSessionDto>.BadRequest(new Error(ErrorCodes.BadRequest, "You don't own this blueprint."));

            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Blueprint selected", createDto.BlueprintId);
            Console.ResetColor();
        }

        var session = mapper.Map<FocusSession>(createDto);
        session.UserId = userId;
        session.StartedAt = DateTime.UtcNow;
        session.TabId = createDto.TabId;

        context.FocusSessions.Add(session);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetFocusSessionDto>(session);
        Console.BackgroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(session.TabId);
        Console.ResetColor();

        if (session.Status == SessionStatusEnum.Active)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine($"Session running: {session.Status} ");
            Console.ResetColor();
        }

        return Result<GetFocusSessionDto>.Success(dto);
    }
    #endregion

    #region END SESSION
    public async Task<Result> EndSessionAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var session = await context.FocusSessions
            .FirstOrDefaultAsync(s => s.UserId == userId && s.EndedAt == null);

        if (session is null)
            return Result.NotFound(
                new Error(ErrorCodes.BadRequest, "There's no active session to complete."));

        session.EndedAt = DateTime.UtcNow;
        session.ActualDuration = session.EndedAt.Value - session.StartedAt;
        

        //End session calculations
        var plannedDuration = TimeSpan.FromMinutes(session.PlannedDurationMinutes);
        var allTasksCompleted = await taskService.AreTasksCompletedAsync();
        var earnedMinutes = (int)session.ActualDuration.Value.TotalMinutes;

        bool isCompleted;

        if (session.ActualDuration >= plannedDuration || allTasksCompleted)
        {
            session.Status = SessionStatusEnum.Completed;
            session.EarnedMinutes = earnedMinutes;
            isCompleted = true;
            Console.BackgroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"Session ended {session.Status} ");
            Console.ResetColor();

        }
        else
        {
            session.Status = SessionStatusEnum.Abandoned;
            session.EarnedMinutes = 0;
            isCompleted = false;
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"Session ended {session.Status} ");
            Console.ResetColor();
        }

        var userBlueprint = await context.UserBlueprints
                .FirstOrDefaultAsync(ub => ub.BlueprintId == session.BlueprintId && ub.UserId == userId);
        if (userBlueprint is not null && session.BlueprintId.HasValue)
        {
            var builtItem = new BuiltItem
            {
                UserBlueprintId = userBlueprint.Id,
                CompletedAt = DateTime.UtcNow,
                ItemStatus = isCompleted ? ItemStatus.Completed : ItemStatus.Damaged,
                IsPlaced = false
            };

            context.BuiltItems.Add(builtItem);
        }

        await context.SaveChangesAsync();

        return Result.Success();
    }

    //Complete Session
    public async Task<Result<GetFocusSessionDto>> CompleteSessionAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var session = await context.FocusSessions
            .FirstOrDefaultAsync(s => s.UserId == userId && s.EndedAt == null);

        if (session is null)
            return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.NotFound, "There's no active session to complete."));

        //has planned duration elapsed
        var endedAt = DateTime.UtcNow;
        var actualDuration = endedAt - session.StartedAt;
        var plannedDuration = TimeSpan.FromMinutes(session.PlannedDurationMinutes);
        //var allTasksCompleted = await taskService.AreTasksCompletedAsync();

        if (actualDuration < plannedDuration)
            return Result<GetFocusSessionDto>.BadRequest(
                new Error(ErrorCodes.BadRequest, "The planned session duration has not elapsed yet."));

        // Complete the session
        session.EndedAt = endedAt;
        session.ActualDuration = actualDuration;
        session.Status = SessionStatusEnum.Completed;
        session.EarnedMinutes = (int)actualDuration.TotalMinutes;

        var user = await context.UserProgress
            .FirstOrDefaultAsync(u => u.UserId == userId);
        if(user is null) return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.Failure, "User progress not found"));
        var earnedMinutes = session.EarnedMinutes ?? 0;
        user.FocusMinutes += earnedMinutes;
        user.TotalFocusMinutes += earnedMinutes;

        Console.BackgroundColor = ConsoleColor.Blue;
        Console.WriteLine($"SEarned minutes: {earnedMinutes} ");
        Console.WriteLine($"SEarned minutes: {user.FocusMinutes} ");
        Console.ResetColor();

        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine($"Session completed: {session.Status} ");
        Console.ResetColor();

        //create completed item
        var userBlueprint = await context.UserBlueprints
                .FirstOrDefaultAsync(ub => ub.BlueprintId == session.BlueprintId && ub.UserId == userId);
        if (userBlueprint is not null && session.BlueprintId.HasValue)
        {
            var builtItem = new BuiltItem
            {
                UserBlueprintId = userBlueprint.Id,
                CompletedAt = DateTime.UtcNow,
                ItemStatus = ItemStatus.Completed,
                IsPlaced = false
            };

            context.BuiltItems.Add(builtItem);
        }

        await context.SaveChangesAsync();
        var dto = mapper.Map<GetFocusSessionDto>(session);

        return Result<GetFocusSessionDto>.Success(dto);
    }

    //Abandon Session
    public async Task<Result<GetFocusSessionDto>> AbandonSessionAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var session = await context.FocusSessions
            .FirstOrDefaultAsync(s => s.UserId == userId && s.EndedAt == null);

        if (session is null)
            return Result<GetFocusSessionDto>.Failure(
                new Error(ErrorCodes.NotFound, "There's no active session to abandon."));

        //has planned duration elapsed
        var endedAt = DateTime.UtcNow;
        var actualDuration = endedAt - session.StartedAt;
        var plannedDuration = TimeSpan.FromMinutes(session.PlannedDurationMinutes);

        if (actualDuration >= plannedDuration) return Result<GetFocusSessionDto>.BadRequest(
                new Error(ErrorCodes.BadRequest, "The planned session duration has elapsed."));

        // Abandon the session
        session.EndedAt = endedAt;
        session.ActualDuration = actualDuration;
        session.Status = SessionStatusEnum.Abandoned;
        session.EarnedMinutes = 0;

        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine($"Session abandoned {session.Status} ");
        Console.ResetColor();

        //create damaged item
        var userBlueprint = await context.UserBlueprints
                .FirstOrDefaultAsync(ub => ub.BlueprintId == session.BlueprintId && ub.UserId == userId);
        if (userBlueprint is not null && session.BlueprintId.HasValue)
        {
            var builtItem = new BuiltItem
            {
                UserBlueprintId = userBlueprint.Id,
                CompletedAt = DateTime.UtcNow,
                ItemStatus = ItemStatus.Damaged,
                IsPlaced = false
            };

            context.BuiltItems.Add(builtItem);
        }

        await context.SaveChangesAsync();
        var dto = mapper.Map<GetFocusSessionDto>(session);

        return Result<GetFocusSessionDto>.Success(dto);
    }

    #endregion

    #region Session Abandonment on browser/tab close
    public async Task<Result> AbandonSessionOnTabCloseAsync(string tabId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var session = await context.FocusSessions
            .FirstOrDefaultAsync(s => s.UserId == userId && s.TabId == tabId && s.EndedAt == null);
        
        if (session is null)
            return Result.Failure(
                new Error(ErrorCodes.NotFound, "There's no active session to abandon."));

        session.EndedAt = DateTime.UtcNow;
        session.Status = SessionStatusEnum.Abandoned;
        var actualDuration = session.EndedAt - session.StartedAt;
        session.ActualDuration = actualDuration;
        session.EarnedMinutes = 0;

        //create damaged item
        var userBlueprint = await context.UserBlueprints
                .FirstOrDefaultAsync(ub => ub.BlueprintId == session.BlueprintId && ub.UserId == userId);
        if (userBlueprint is not null && session.BlueprintId.HasValue)
        {
            var builtItem = new BuiltItem
            {
                UserBlueprintId = userBlueprint.Id,
                CompletedAt = DateTime.UtcNow,
                ItemStatus = ItemStatus.Damaged,
                IsPlaced = false
            };

            context.BuiltItems.Add(builtItem);
        }

        await context.SaveChangesAsync();

        return Result.Success();
    }

    #endregion
}
