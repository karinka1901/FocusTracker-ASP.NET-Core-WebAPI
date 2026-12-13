using FocusTracker.Application.DTOs.UserProgress;
using FocusTracker.Common.Results;

namespace FocusTracker.Application.Contracts
{
    public interface IUserProgressService
    {
        Task<Result> AddFocusMinutesAsync(int minutes);
        Task<Result<GetUserProgressDto>> GetProgressAsync();
        Task<Result> SpendFocusMinutesAsync(int minutes);
    }
}