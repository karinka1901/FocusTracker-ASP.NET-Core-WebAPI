using FocusTracker.Application.DTOs.Auth;
using FocusTracker.Common.Results;

namespace FocusTracker.Application.Contracts;

public interface IUserService
{
    string UserId { get; }
    Task<Result<string>> LoignAsync(LoginUserDto loginUserDto);
    Task<Result<RegisteredUserDto>> RegisterAsync(RegisterUserDto registerUserDto);
    Task<Result> PromoteToAdminAsync(string email);
}