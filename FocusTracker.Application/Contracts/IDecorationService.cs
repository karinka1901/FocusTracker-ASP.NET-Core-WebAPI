using FocusTracker.Application.DTOs.Decorations;
using FocusTracker.Common.Results;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

namespace FocusTracker.Application.Contracts
{
    public interface IDecorationService
    {
        Task<Result<GetDecorationDto>> GetDecorationItemAsync(int decorId);
        Task<Result<IEnumerable<GetDecorationDto>>> GetDecorationsAsync();
        Task<Result<IEnumerable<GetUserDecorationDto>>> GetUserDecorationsAsync();
        Task<Result<GetUserDecorationDto>> PlaceDecorationAsync(int decorId);
        Task<Result<GetUserDecorationDto>> PurchaseDecorationAsync(int decorId);
        Task<Result<GetUserDecorationDto>> RemoveDecorationAsync(int decorId);
        Task<Result<GetDecorationDto>> CreateDecorationAsync(CreateDecorationDto createDto);
        Task<Result> UpdateDecorationAsync(int decorId, JsonPatchDocument<UpdateDecorationDto> patchDoc);
    }
}