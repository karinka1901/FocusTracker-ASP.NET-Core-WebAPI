using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Common.Results;

namespace FocusTracker.Application.Contracts
{
    public interface IFocusSessionService
    {
        Task<Result<GetFocusSessionDto>> CreateSessionAsync(CreateFocusSessionDto createDto);
        Task<Result> EndSessionAsync();
        Task<Result<GetFocusSessionDto>> GetFocusSessionAsync(int sessionId);
        Task<Result<IEnumerable<GetFocusSessionsDto>>> GetFocusSessionsAsync();
    }
}