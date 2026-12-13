using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Auth;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Options;
using FocusTracker.Common.Results;
using FocusTracker.Domain.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Build.Framework;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FocusTracker.Application.Services;

public class UserService(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtSettings, IHttpContextAccessor httpContextAccessor, FocusTrackerDbContext context) : IUserService
{
    public async Task<Result<RegisteredUserDto>> RegisterAsync(RegisterUserDto registerUserDto)
    {
        var user = new ApplicationUser
        {
            Email = registerUserDto.Email,
            UserName = registerUserDto.DisplayName,
            DisplayName = registerUserDto.DisplayName,
            
        };

        var result = await userManager.CreateAsync(user, registerUserDto.Password); // CreateAsync method creates a new user in the database with the specified password. It returns an IdentityResult object that indicates whether the operation was successful or not.
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new Error(ErrorCodes.BadRequest, e.Description)).ToArray();
            return Result<RegisteredUserDto>.BadRequest(errors); // MapErrorsToResponse method maps the IdentityResult errors to a proper HTTP response. It returns a BadRequest response with the error descriptions.
        }

        var roleName = RoleNames.User;
        var roleResult = await userManager.AddToRoleAsync(user, RoleNames.User);
        if (!roleResult.Succeeded)
        {
            var errors = roleResult.Errors
                .Select(e => new Error(ErrorCodes.BadRequest, e.Description))
                .ToArray();

            return Result<RegisteredUserDto>.BadRequest(errors);
        }
        //User Progress Init
        var userProgress = new UserProgress
        {
            UserId = user.Id,
            FocusMinutes = 0,
            TotalFocusMinutes = 0
        };
        context.UserProgress.Add(userProgress);
        await context.SaveChangesAsync();

        var registeredUserDto = new RegisteredUserDto
        {
            Email = user.Email,
            DisplayName = registerUserDto.DisplayName,
            Id = user.Id,
            Role = roleName,
        };
        return Result<RegisteredUserDto>.Success(registeredUserDto);
    }

    public async Task<Result<string>> LoignAsync(LoginUserDto loginUserDto)
    {
        var user = await userManager.FindByEmailAsync(loginUserDto.Email);
        if (user is null)
        {
            return Result<string>.Failure(new Error(ErrorCodes.BadRequest, "Invalid credentials"));
        }

        var valid = await userManager.CheckPasswordAsync(user, loginUserDto.Password);
        if (!valid)
        {
            return Result<string>.Failure(new Error(ErrorCodes.BadRequest, "Invalid credentials"));
        }

        //Issue a token
        var token = await GenerateToken(user);


        return Result<string>.Success(token);
    }
    private async Task<string> GenerateToken(ApplicationUser user)
    {
        //Set basic user claim
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new (JwtRegisteredClaimNames.Email, user.Email),
            new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), //random value when generated
            //new Claim(JwtRegisteredClaimNames.Name, $"{user.FirstName} {user.LastName}")
            new Claim(JwtRegisteredClaimNames.Name, user.DisplayName)
        };

        //set user role claims
        var roles = await userManager.GetRolesAsync(user);
        var roleClaims = roles.Select(x => new Claim(ClaimTypes.Role, x)).ToList();

        claims = claims.Union(roleClaims).ToList();

        //SetJwtKey credentials
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Value.Key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //Create an encoded token
        var token = new JwtSecurityToken(
            issuer: jwtSettings.Value.Issuer,
            audience: jwtSettings.Value.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(jwtSettings.Value.DurationInMinutes)),
            signingCredentials: credentials
            );

        //Return token value
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public string UserId => httpContextAccessor?
           .HttpContext?
           .User?
           .FindFirst(JwtRegisteredClaimNames.Sub)?.Value
       ?? httpContextAccessor?
           .HttpContext?
           .User?
           .FindFirst(ClaimTypes.NameIdentifier)?.Value
       ?? string.Empty;

    #region temp function to promote me as an ADMIN
    public async Task<Result> PromoteToAdminAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result.Failure(
                new Error(ErrorCodes.NotFound, "User not found."));

        if (await userManager.IsInRoleAsync(user, RoleNames.Admin))
            return Result.Success();

        var result = await userManager.AddToRoleAsync(user, RoleNames.Admin);

        if (!result.Succeeded)
            return Result.Failure(
                result.Errors.Select(e =>
                    new Error(ErrorCodes.Validation, e.Description)).ToArray());

        return Result.Success();
    }
    #endregion
}
