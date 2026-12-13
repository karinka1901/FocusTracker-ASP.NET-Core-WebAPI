using AutoMapper;
using AutoMapper.QueryableExtensions;
using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Application.DTOs.UserProgress;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Application.Services;

public class UserProgressService(FocusTrackerDbContext context, IUserService userService, IMapper mapper) : IUserProgressService
{
    public async Task<Result<GetUserProgressDto>> GetProgressAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserProgressDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var progressRecord = await context.UserProgress
            .Where(p => p.UserId == userId)
            .ProjectTo<GetUserProgressDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (progressRecord is null)
            return Result<GetUserProgressDto>.NotFound();


        return Result<GetUserProgressDto>.Success(progressRecord);
    }

    public async Task<Result> AddFocusMinutesAsync(int minutes) 
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var progressRecord = await context.UserProgress
            .Where(p => p.UserId == userId)
            .FirstOrDefaultAsync();
        if (progressRecord is null)
            return Result.NotFound();

        if (minutes <= 0)
            return Result.Failure(new Error(ErrorCodes.Validation, "Minutes cannot be lower than 0"));

        progressRecord.FocusMinutes += minutes;
        progressRecord.TotalFocusMinutes += minutes;

        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> SpendFocusMinutesAsync(int minutes) 
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var progressRecord = await context.UserProgress
            .Where(p => p.UserId == userId)
            .FirstOrDefaultAsync();
        if (progressRecord is null)
            return Result.NotFound();

        if (minutes <= 0)
            return Result.Failure(new Error(ErrorCodes.Validation, "Minutes must be greater than zero."));
        if(progressRecord.FocusMinutes < minutes)
            return Result.Failure(new Error(ErrorCodes.Validation, "Insufficient Focus Minutes."));

        progressRecord.FocusMinutes -= minutes;

        await context.SaveChangesAsync();

        return Result.Success();
    }

    
}
