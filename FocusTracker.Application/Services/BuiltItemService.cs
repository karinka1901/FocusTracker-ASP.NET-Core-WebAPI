using AutoMapper;
using AutoMapper.QueryableExtensions;
using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Blueprint;
using FocusTracker.Application.DTOs.BuiltItem;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Enums;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Application.Services;

public class BuiltItemService(FocusTrackerDbContext context, IUserService userService, IMapper mapper) : IBuiltItemService
{
    public async Task<Result<GetBuiltItemDto>> CreateBuiltItemAsync(CreateBuiltItemDto createDto)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetBuiltItemDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var blueprintExists = await context.UserBlueprints
            .AnyAsync(ub => ub.Id == createDto.UserBlueprintId && ub.UserId == userId);
        if (!blueprintExists)
            return Result<GetBuiltItemDto>.Failure(
                new Error(ErrorCodes.NotFound, "Blueprint doesnt exist."));

        var hasActiveConstruction = await context.BuiltItems
            .AnyAsync(b => b.UserBlueprint.UserId == userId && b.ItemStatus == ItemStatus.InProgress);

        if (hasActiveConstruction)
            return Result<GetBuiltItemDto>.Failure(
                new Error(ErrorCodes.Validation, "You already have an active construction project."));

        var item = mapper.Map<BuiltItem>(createDto);

        item.ItemStatus = ItemStatus.InProgress;
        item.IsPlaced = false;

        context.BuiltItems.Add(item);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetBuiltItemDto>(item);

        return Result<GetBuiltItemDto>.Success(dto);
    }

    public async Task<Result<IEnumerable<GetBuiltItemDto>>> GetBuiltItemsAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<IEnumerable<GetBuiltItemDto>>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var builtItems = await context.BuiltItems
            .Where(b => b.UserBlueprint.UserId == userId)
            .ProjectTo<GetBuiltItemDto>(mapper.ConfigurationProvider)
            .OrderByDescending(b => b.ItemStatus)
            .ToListAsync();

        return Result<IEnumerable<GetBuiltItemDto>>.Success(builtItems);
    }

    public async Task<Result<GetBuiltItemDto>> GetBuiltItemByIdAsync(int itemId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetBuiltItemDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var builtItem = await context.BuiltItems
            .Where(b => b.UserBlueprint.UserId == userId && b.Id == itemId)
            .ProjectTo<GetBuiltItemDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (builtItem is null)
            return Result<GetBuiltItemDto>.Failure(
                new Error(ErrorCodes.NotFound, "Built item not found."));

        return Result<GetBuiltItemDto>.Success(builtItem);
    }

    public async Task<Result> PlaceBuiltItemAsync(int itemId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var builtItem = await context.BuiltItems
            .FirstOrDefaultAsync(b => b.UserBlueprint.UserId == userId && b.Id == itemId);
        if (builtItem is null)
            return Result.Failure(new Error(ErrorCodes.NotFound, "Built item not found."));

        if (builtItem.ItemStatus != ItemStatus.Completed)
            return Result.Failure(new Error(ErrorCodes.Validation, "Item must be completed before it can be placed."));

        if (builtItem.IsPlaced)
            return Result.Failure(new Error(ErrorCodes.Validation, "Item is already placed."));

        builtItem.IsPlaced = true;

        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> RemoveBuiltItemAsync(int itemId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var builtItem = await context.BuiltItems
            .FirstOrDefaultAsync(b => b.UserBlueprint.UserId == userId && b.Id == itemId);
        if (builtItem is null)
            return Result.Failure(new Error(ErrorCodes.NotFound, "Built item not found."));

        if (builtItem.ItemStatus != ItemStatus.Completed)
            return Result.Failure(new Error(ErrorCodes.Validation, "Item must be completed before it can be interacted with."));

        if (!builtItem.IsPlaced)
            return Result.Failure(new Error(ErrorCodes.Validation, "Item is not placed."));

        builtItem.IsPlaced = false;

        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteBuiltItemByAsync(int itemId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var builtItem = await context.BuiltItems
            .Where(b => b.UserBlueprint.UserId == userId && b.Id == itemId)
            .FirstOrDefaultAsync();

        if (builtItem is null)
            return Result.Failure(
                new Error(ErrorCodes.NotFound, "Built item not found."));

        context.BuiltItems.Remove(builtItem);
        await context.SaveChangesAsync();

        return Result.Success();
    }
}
