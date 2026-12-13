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
        Task<Result<GetUserBlueprintDto>> PlaceBlueprintAsync(int blueprintId);
        Task<Result<GetUserBlueprintDto>> PurchaseBlueprintAsync(int blueprintId);
        Task<Result<GetUserBlueprintDto>> RemoveBlueprintAsync(int blueprintId);
        Task<Result<GetBlueprintDto>> CreateBlueprintsAsync(CreateBlueprintDto createDto);
        Task<Result> UpdateBlueprintAsync(int blueprintId, JsonPatchDocument<UpdateBlueprintto> patchDoc);
    }
}