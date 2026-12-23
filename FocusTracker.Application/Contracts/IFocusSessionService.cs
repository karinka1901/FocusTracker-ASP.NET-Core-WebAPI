using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Application.Contracts
{
    public interface IFocusSessionService
    {
        Task<Result<GetFocusSessionDto>> CreateSessionAsync(CreateFocusSessionDto createDto);
        Task<Result> EndSessionAsync();
        Task<Result<GetFocusSessionDto>> GetFocusSessionAsync(int sessionId);
        Task<Result<IEnumerable<GetFocusSessionsDto>>> GetFocusSessionsAsync();
        Task<Result<GetFocusSessionDto>> GetActiveSessiionAsync(string tabId);
        Task<Result<GetFocusSessionDto>> CompleteSessionAsync();
        Task<Result<GetFocusSessionDto>> AbandonSessionAsync();
        Task<Result> AbandonSessionOnTabCloseAsync(string tabId);
    }
}