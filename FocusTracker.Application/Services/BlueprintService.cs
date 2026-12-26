using AutoMapper;
using AutoMapper.QueryableExtensions;
using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Blueprint;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Application.Services;

public class BlueprintService(FocusTrackerDbContext context, IUserService userService, IMapper mapper) : IBlueprintService
{
    #region USER
    public async Task<Result<IEnumerable<GetBlueprintDto>>> GetBlueprintsAsync()
    {
        var blueprints = await context.Blueprints
            .ProjectTo<GetBlueprintDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        if (!blueprints.Any())
            return Result<IEnumerable<GetBlueprintDto>>.Failure(new Error(ErrorCodes.NotFound, "No Blueprints availiable"));
        #region ADD FILTERING LATER
        #endregion

        return Result<IEnumerable<GetBlueprintDto>>.Success(blueprints);
    }

    public async Task<Result<GetBlueprintDto>> GetBlueprintItemAsync(int blueprintId)
    {
        var blueprintItem = await context.Blueprints
            .Where(b => b.Id == blueprintId)
            .ProjectTo<GetBlueprintDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (blueprintItem is null)
            return Result<GetBlueprintDto>.Failure(new Error(ErrorCodes.NotFound, "No blueprint item was found"));

        return Result<GetBlueprintDto>.Success(blueprintItem);
    }

    public async Task<Result<IEnumerable<GetUserBlueprintDto>>> GetUserBlueprintsAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<IEnumerable<GetUserBlueprintDto>>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var userBlueprints = await context.UserBlueprints
            .Where(b => b.UserId == userId)
            .ProjectTo<GetUserBlueprintDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        if (!userBlueprints.Any())
            return Result<IEnumerable<GetUserBlueprintDto>>.Failure(new Error(ErrorCodes.NotFound, "User blueprint Library is empty."));

        return Result<IEnumerable<GetUserBlueprintDto>>.Success(userBlueprints);
    }
    public async Task<Result<GetUserBlueprintDto>> GetUserBlueprintAsync(int blueprintId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserBlueprintDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var userBlueprint = await context.UserBlueprints
            .Where(b => b.UserId == userId && b.BlueprintId == blueprintId)
            .ProjectTo<GetUserBlueprintDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if(userBlueprint is null) return Result<GetUserBlueprintDto>.Failure(new Error(ErrorCodes.NotFound, $"Blueprint withid {blueprintId} doesnt exist."));

        return Result<GetUserBlueprintDto>.Success(userBlueprint);
    }

    public async Task<Result<GetUserBlueprintDto>> PurchaseBlueprintAsync(int blueprintId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserBlueprintDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var blueprintItem = await context.Blueprints
            .Where(b => b.Id == blueprintId)
            .FirstOrDefaultAsync();
        if (blueprintItem is null)
            return Result<GetUserBlueprintDto>.Failure(new Error(ErrorCodes.NotFound, "Blueprint Item not found."));

        //User ownership
        var alreadyOwned = await context.UserBlueprints
            .AnyAsync(ud => ud.UserId == userId && ud.BlueprintId == blueprintId);
        if (alreadyOwned)
            return Result<GetUserBlueprintDto>.Failure(new Error(ErrorCodes.Validation, "You already own this blueprint."));

        //User progress
        var userProgress = await context.UserProgress
            .FirstOrDefaultAsync(p => p.UserId == userId);
        if (userProgress is null)
            return Result<GetUserBlueprintDto>.NotFound();

        //Can user afford the purchase
        if (userProgress.FocusMinutes < blueprintItem.PriceInMinutes)
            return Result<GetUserBlueprintDto>.Failure(new Error(ErrorCodes.Validation, "Insufficient Focus Minutes."));

        //Purchase logic
        await using var transaction = await context.Database.BeginTransactionAsync();

        userProgress.FocusMinutes -= blueprintItem.PriceInMinutes;

        var userBlueprint = new UserBlueprint
        {
            UserId = userId,
            BlueprintId = blueprintId,
            Blueprints = blueprintItem,
            UnlockedAt = DateTime.UtcNow,
        };

        context.UserBlueprints.Add(userBlueprint);

        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        var dto = mapper.Map<GetUserBlueprintDto>(userBlueprint);

        return Result<GetUserBlueprintDto>.Success(dto);
    }

    public async Task<Result> DeleteUserBlueprintAsync(int blueprintId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var blueprintItem = await context.UserBlueprints
            .FirstOrDefaultAsync(b => b.Id == blueprintId && b.UserId == userId);

        if (blueprintItem is null)
            return Result.NotFound(new Error(ErrorCodes.NotFound, "Blueprint Item not found. You don't own this blueprint"));

        context.UserBlueprints.Remove(blueprintItem);
        await context.SaveChangesAsync();

        return Result.Success();
    }

    #endregion

    #region ADMIN
    public async Task<Result<GetBlueprintDto>> CreateBlueprintAdminAsync(CreateBlueprintDto createDto)
    {
        var blueprintExists = await context.Blueprints
            .AnyAsync(b => b.Name == createDto.Name);

        if (blueprintExists)
            return Result<GetBlueprintDto>.Failure(new Error(ErrorCodes.Validation, "blueprint already exists."));

        var blueprint = mapper.Map<Blueprint>(createDto);
        context.Blueprints.Add(blueprint);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetBlueprintDto>(blueprint);
        return Result<GetBlueprintDto>.Success(dto);
    }

    public async Task<Result> UpdateBlueprintAdminAsync(int blueprintId, JsonPatchDocument<UpdateBlueprintDto> patchDoc)
    {
        //Find blueprint
        var blueprint = await context.Blueprints
            .Where(b => b.Id == blueprintId)
            .FirstOrDefaultAsync();
        if (blueprint is null)
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"blueprint '{blueprintId}' was not found"));

        //Check that patchDoc isn't null
        if (patchDoc is null)
            return Result.BadRequest(
                new Error(ErrorCodes.Validation, "Patch document cannot be empty."));
        
        //Map entity to DTO
        var blueprintDto = mapper.Map<UpdateBlueprintDto>(blueprint);

        //Apply patch
        patchDoc.ApplyTo(blueprintDto);

        //Validate DTO
        if (blueprintDto.Id != blueprintId)
            return Result.BadRequest(new Error(ErrorCodes.Validation, $"Cannot modify the Id field"));

        //Check for duplicate names
        var normalisedName = blueprintDto.Name.Trim().ToLower();
        var duplicateExists = await context.Blueprints
            .AnyAsync(b => b.Name.Trim().ToLower() == normalisedName && b.Id != blueprintId);

        if (duplicateExists)
            return Result.Failure(new Error(ErrorCodes.Conflict, "blueprint name already exists."));

        //Map DTO back to entity
        mapper.Map(blueprintDto, blueprint);

        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteBlueprintAdminAsync(int blueprintId)
    {
        var blueprintItem = await context.Blueprints
            .Where(b => b.Id == blueprintId )
            .FirstOrDefaultAsync();
        if (blueprintItem is null)
            return Result.NotFound(new Error(ErrorCodes.NotFound, "Blueprint Item not found. You don't own this blueprint"));

        context.Blueprints.Remove(blueprintItem);
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteUserBlueprintAdminAsync(string userId, int blueprintId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Result.NotFound(new Error(ErrorCodes.NotFound, "User is not found."));

        var blueprintItem = await context.UserBlueprints
            .FirstOrDefaultAsync(b => b.Id == blueprintId && b.UserId == userId);

        if (blueprintItem is null)
            return Result.NotFound(new Error(ErrorCodes.NotFound, "Blueprint Item not found. You don't own this blueprint"));

        context.UserBlueprints.Remove(blueprintItem);
        await context.SaveChangesAsync();

        return Result.Success();
    }
    #endregion

}
