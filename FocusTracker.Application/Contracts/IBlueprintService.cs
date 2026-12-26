using FocusTracker.Application.DTOs.Blueprint;
using FocusTracker.Common.Results;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

namespace FocusTracker.Application.Contracts
{
    public interface IBlueprintService
    {
        Task<Result<GetBlueprintDto>> GetBlueprintItemAsync(int blueprintId);
        Task<Result<IEnumerable<GetBlueprintDto>>> GetBlueprintsAsync();
        Task<Result<IEnumerable<GetUserBlueprintDto>>> GetUserBlueprintsAsync();
        Task<Result<GetUserBlueprintDto>> GetUserBlueprintAsync(int blueprintId);
        Task<Result<GetUserBlueprintDto>> PurchaseBlueprintAsync(int blueprintId);
        Task<Result> DeleteUserBlueprintAsync(int blueprintId);

        //Admin
        Task<Result<GetBlueprintDto>> CreateBlueprintAdminAsync(CreateBlueprintDto createDto);
        Task<Result> UpdateBlueprintAdminAsync(int blueprintId, JsonPatchDocument<UpdateBlueprintDto> patchDoc);
        Task<Result> DeleteBlueprintAdminAsync(int blueprintId);
        Task<Result> DeleteUserBlueprintAdminAsync(string userId, int blueprintId);
    }
}