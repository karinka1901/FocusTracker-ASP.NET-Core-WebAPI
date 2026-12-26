using FocusTracker.Application.DTOs.BuiltItem;
using FocusTracker.Common.Results;

namespace FocusTracker.Application.Contracts
{
    public interface IBuiltItemService
    {
        Task<Result<GetBuiltItemDto>> CreateBuiltItemAsync(CreateBuiltItemDto createDto);
        Task<Result<GetBuiltItemDto>> GetBuiltItemByIdAsync(int itemId);
        Task<Result<IEnumerable<GetBuiltItemDto>>> GetBuiltItemsAsync();
        Task<Result> PlaceBuiltItemAsync(int itemId);
        Task<Result> RemoveBuiltItemAsync(int itemId);
        Task<Result> DeleteBuiltItemByAsync(int itemId);
    }
}