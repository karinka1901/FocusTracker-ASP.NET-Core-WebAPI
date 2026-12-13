using AutoMapper;
using AutoMapper.QueryableExtensions;
using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Decorations;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Application.Services;

public class DecorationService(FocusTrackerDbContext context, IUserService userService, IMapper mapper) : IDecorationService
{
    public async Task<Result<IEnumerable<GetDecorationDto>>> GetDecorationsAsync()
    {
        var decorations = await context.Decorations
            .ProjectTo<GetDecorationDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        if (!decorations.Any())
            return Result<IEnumerable<GetDecorationDto>>.Failure(new Error(ErrorCodes.NotFound, "No Decorations availiable"));
        #region ADD FILTERING LATER
        #endregion

        return Result<IEnumerable<GetDecorationDto>>.Success(decorations);
    }

    public async Task<Result<GetDecorationDto>> GetDecorationItemAsync(int decorId)
    {
        var decorationItem = await context.Decorations
            .Where(d => d.Id == decorId)
            .ProjectTo<GetDecorationDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (decorationItem is null)
            return Result<GetDecorationDto>.Failure(new Error(ErrorCodes.NotFound, "No decoration item was found"));

        return Result<GetDecorationDto>.Success(decorationItem);
    }

    public async Task<Result<IEnumerable<GetUserDecorationDto>>> GetUserDecorationsAsync()
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<IEnumerable<GetUserDecorationDto>>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        var userDecorations = await context.UserDecorations
            .Where(d => d.UserId == userId)
            .ProjectTo<GetUserDecorationDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        if (!userDecorations.Any())
            return Result<IEnumerable<GetUserDecorationDto>>.Failure(new Error(ErrorCodes.NotFound, "User Decoration Library is empty."));

        return Result<IEnumerable<GetUserDecorationDto>>.Success(userDecorations);
    }

    public async Task<Result<GetDecorationDto>> CreateDecorationAsync(CreateDecorationDto createDto)
    {
        var decorationExists = await context.Decorations
            .AnyAsync(d => d.Name == createDto.Name);

        if (decorationExists)
            return Result<GetDecorationDto>.Failure(new Error(ErrorCodes.Validation, "Decoration already exists."));

        var decoration = mapper.Map<Decoration>(createDto);
        context.Decorations.Add(decoration);
        await context.SaveChangesAsync();

        var dto = mapper.Map<GetDecorationDto>(decoration);
        return Result<GetDecorationDto>.Success(dto);
    }

    public async Task<Result> UpdateDecorationAsync(int decorId, JsonPatchDocument<UpdateDecorationDto> patchDoc)
    {
        //Find decoration
        var decoration = await context.Decorations
            .Where(d => d.Id == decorId)
            .FirstOrDefaultAsync();
        if (decoration is null)
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Decoration '{decorId}' was not found"));

        //Check that patchDoc isn't null
        if (patchDoc is null)
            return Result.BadRequest(
                new Error(ErrorCodes.Validation, "Patch document cannot be empty."));
        
        //Map entity to DTO
        var decorationDto = mapper.Map<UpdateDecorationDto>(decoration);

        //Apply patch
        patchDoc.ApplyTo(decorationDto);

        //Validate DTO
        if (decorationDto.Id != decorId)
            return Result.BadRequest(new Error(ErrorCodes.Validation, $"Cannot modify the Id field"));

        //Check for duplicate names
        var normalisedName = decorationDto.Name.Trim().ToLower();
        var duplicateExists = await context.Decorations
            .AnyAsync(d => d.Name.Trim().ToLower() == normalisedName && d.Id != decorId);

        if (duplicateExists)
            return Result.Failure(new Error(ErrorCodes.Conflict, "Decoration name already exists."));

        //Map DTO back to entity
        mapper.Map(decorationDto, decoration);

        await context.SaveChangesAsync();

        return Result.Success();

    }

    public async Task<Result<GetUserDecorationDto>> PurchaseDecorationAsync(int decorId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserDecorationDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var decorationItem = await context.Decorations
            .Where(d => d.Id == decorId)
            .FirstOrDefaultAsync();
        if (decorationItem is null)
            return Result<GetUserDecorationDto>.Failure(new Error(ErrorCodes.NotFound, "Decoration Item not found."));

        //User ownership
        var alreadyOwned = await context.UserDecorations
            .AnyAsync(ud => ud.UserId == userId && ud.DecorationId == decorId);
        if (alreadyOwned)
            return Result<GetUserDecorationDto>.Failure(new Error(ErrorCodes.Validation, "You already own this decoration."));

        //User progress
        var userProgress = await context.UserProgress
            .FirstOrDefaultAsync(p => p.UserId == userId);
        if (userProgress is null)
            return Result<GetUserDecorationDto>.NotFound();

        //Can user afford the purchase
        if (userProgress.FocusMinutes < decorationItem.RequiredMinutes)
            return Result<GetUserDecorationDto>.Failure(new Error(ErrorCodes.Validation, "Insufficient Focus Minutes."));

        //Purchase logic
        await using var transaction = await context.Database.BeginTransactionAsync();

        userProgress.FocusMinutes -= decorationItem.RequiredMinutes;

        var userDecoration = new UserDecoration
        {
            UserId = userId,
            DecorationId = decorId,
            Decoration = decorationItem,
            UnlockedAt = DateTime.UtcNow,
            IsPlaced = false
        };

        context.UserDecorations.Add(userDecoration);

        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        var dto = mapper.Map<GetUserDecorationDto>(userDecoration);

        return Result<GetUserDecorationDto>.Success(dto);
    }

    public async Task<Result<GetUserDecorationDto>> PlaceDecorationAsync(int decorId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserDecorationDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var decorationItem = await context.UserDecorations
            .Include(d => d.Decoration)
            .Where(d => d.DecorationId == decorId && d.UserId == userId)
            .FirstOrDefaultAsync();
        if (decorationItem is null)
            return Result<GetUserDecorationDto>.Failure(new Error(ErrorCodes.NotFound, "Decoration Item not found. You don't own this decoration"));

        decorationItem.IsPlaced = true;

        await context.SaveChangesAsync();

        var dto = mapper.Map<GetUserDecorationDto>(decorationItem);

        return Result<GetUserDecorationDto>.Success(dto);

    }
    public async Task<Result<GetUserDecorationDto>> RemoveDecorationAsync(int decorId)
    {
        var userId = userService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<GetUserDecorationDto>.Failure(
                new Error(ErrorCodes.Validation, "User is not authenticated."));

        //Single item
        var decorationItem = await context.UserDecorations
            .Include(d => d.Decoration)
            .Where(d => d.DecorationId == decorId && d.UserId == userId)
            .FirstOrDefaultAsync();
        if (decorationItem is null)
            return Result<GetUserDecorationDto>.Failure(new Error(ErrorCodes.NotFound, "Decoration Item not found. You don't own this decoration"));

        //check if unplaced already
        if (!decorationItem.IsPlaced)
            return Result<GetUserDecorationDto>.Failure(
                new Error(ErrorCodes.Validation, "Decoration is already removed."));

        decorationItem.IsPlaced = false;

        await context.SaveChangesAsync();

        var dto = mapper.Map<GetUserDecorationDto>(decorationItem);

        return Result<GetUserDecorationDto>.Success(dto);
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
