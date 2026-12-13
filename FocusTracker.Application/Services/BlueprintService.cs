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
            .Where(d => d.Id == blueprintId)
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
            .Where(d => d.UserId == userId)
            .ProjectTo<GetUserBlueprintDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        if (!userBlueprints.Any())
            return Result<IEnumerable<GetUserBlueprintDto>>.Failure(new Error(ErrorCodes.NotFound, "User blueprint Library is empty."));

        return Result<IEnumerable<GetUserBlueprintDto>>.Success(userBlueprints);
    }

    public async Task<Result<GetBlueprintDto>> CreateBlueprintsAsync(CreateBlueprintDto createDto)
    {
        var decorationExists = await context.Blueprints
            .AnyAsync(d => d.Name == createDto.Name);

        if (decorationExists)
            return Result<GetBlueprintDto>.Failure(new Error(ErrorCodes.Validation, "blueprint already exists."));

        var blueprint = mapper.Map<Blueprint>(createDto);
        context.Blueprints.Add(blueprint);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetBlueprintDto>(blueprint);
        return Result<GetBlueprintDto>.Success(dto);
    }

    public async Task<Result> UpdateBlueprintAsync(int blueprintId, JsonPatchDocument<UpdateBlueprintto> patchDoc)
    {
        //Find blueprint
        var blueprint = await context.Blueprints
            .Where(d => d.Id == blueprintId)
            .FirstOrDefaultAsync();
        if (blueprint is null)
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"blueprint '{blueprintId}' was not found"));

        //Check that patchDoc isn't null
        if (patchDoc is null)
            return Result.BadRequest(
                new Error(ErrorCodes.Validation, "Patch document cannot be empty."));
        
        //Map entity to DTO
        var blueprintDto = mapper.Map<UpdateBlueprintto>(blueprint);

        //Apply patch
        patchDoc.ApplyTo(blueprintDto);

        //Validate DTO
        if (blueprintDto.Id != blueprintId)
            return Result.BadRequest(new Error(ErrorCodes.Validation, $"Cannot modify the Id field"));

        //Check for duplicate names
        var normalisedName = blueprintDto.Name.Trim().ToLower();
        var duplicateExists = await context.Blueprints
            .AnyAsync(d => d.Name.Trim().ToLower() == normalisedName && d.Id != blueprintId);

        if (duplicateExists)
            return Result.Failure(new Error(ErrorCodes.Conflict, "blueprint name already exists."));

        //Map DTO back to entity
        mapper.Map(blueprintDto, blueprint);

        await context.SaveChangesAsync();

        return Result.Success();

    }

    public async Task<Result<GetUserBlueprintDto>> PurchaseBlueprintAsync(int blueprintId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserBlueprintDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var blueprintItem = await context.Blueprints
            .Where(d => d.Id == blueprintId)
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
        if (userProgress.FocusMinutes < blueprintItem.RequiredMinutes)
            return Result<GetUserBlueprintDto>.Failure(new Error(ErrorCodes.Validation, "Insufficient Focus Minutes."));

        //Purchase logic
        await using var transaction = await context.Database.BeginTransactionAsync();

        userProgress.FocusMinutes -= blueprintItem.RequiredMinutes;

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

    public async Task<Result<GetUserBlueprintDto>> PlaceBlueprintAsync(int blueprintId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserBlueprintDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var blueprintItem = await context.UserBlueprints
            .Include(d => d.Blueprints)
            .Where(d => d.BlueprintId == blueprintId && d.UserId == userId)
            .FirstOrDefaultAsync();
        if (blueprintItem is null)
            return Result<GetUserBlueprintDto>.Failure(new Error(ErrorCodes.NotFound, "blueprint Item not found. You don't own this blueprint"));

       // blueprintItem.IsPlaced = true;

        await context.SaveChangesAsync();

        var dto = mapper.Map<GetUserBlueprintDto>(blueprintItem);

        return Result<GetUserBlueprintDto>.Success(dto);

    }
    public async Task<Result<GetUserBlueprintDto>> RemoveBlueprintAsync(int blueprintId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserBlueprintDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var blueprintItem = await context.UserBlueprints
            .Include(d => d.Blueprints)
            .Where(d => d.BlueprintId == blueprintId && d.UserId == userId)
            .FirstOrDefaultAsync();
        if (blueprintItem is null)
            return Result<GetUserBlueprintDto>.Failure(new Error(ErrorCodes.NotFound, "Blueprint Item not found. You don't own this blueprint"));

        //check if unplaced already
        //if (!blueprintItem.IsPlaced)
        //    return Result<GetUserDecorationDto>.Failure(
        //        new Error(ErrorCodes.Validation, "blueprint is already removed."));

        //blueprintItem.IsPlaced = false;

        await context.SaveChangesAsync();

        var dto = mapper.Map<GetUserBlueprintDto>(blueprintItem);

        return Result<GetUserBlueprintDto>.Success(dto);
    }

    //#region Helpers
    //private Result<string> GetAuthenticatedUserId()
    //{
    //    var userId = userService.UserId;

    //    if (string.IsNullOrWhiteSpace(userId))
    //        return Result<string>.Failure(
    //            new Error(ErrorCodes.Validation, "User is not authenticated."));

    //    return Result<string>.Success(userId);
    //}


    //#endregion

}
