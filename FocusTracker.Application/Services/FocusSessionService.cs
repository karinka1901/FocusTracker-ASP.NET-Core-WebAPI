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
using System.Xml.XPath;

namespace FocusTracker.Application.Services;

public class FocusSessionService(FocusTrackerDbContext context, IMapper mapper, IUserService userService, ITaskItemService taskService) : IFocusSessionService
{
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
        }

        var session = mapper.Map<FocusSession>(createDto);
        session.UserId = userId;
        context.FocusSessions.Add(session);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetFocusSessionDto>(session);

        return Result<GetFocusSessionDto>.Success(dto);
    }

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
            
        }
        else
        {
            session.Status = SessionStatusEnum.Abandoned;
            session.EarnedMinutes = 0;
            isCompleted = false;
        }

        var userBlueprint = await context.UserBlueprints
                .FirstOrDefaultAsync(ub => ub.BlueprintId == session.BlueprintId && ub.UserId == userId);
        if (userBlueprint is not null && session.BlueprintId.HasValue)
        {
            var builtItem = new BuiltItem
            {
                UserBLueprintId = userBlueprint.BlueprintId,
                CompletedAt = DateTime.UtcNow,
                ItemStatus = isCompleted ? ItemStatus.Completed : ItemStatus.Damaged,
                IsPlaced = false
            };

            context.BuiltItems.Add(builtItem);
        }

        await context.SaveChangesAsync();

        return Result.Success();
    }

    #region HELPERS

    private void SessionCompleted()
    {

    }


    #endregion
}
