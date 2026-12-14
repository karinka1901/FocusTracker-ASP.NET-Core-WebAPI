using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.UserProgress;
using FocusTracker.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserProgressController(IUserProgressService userProgressService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<GetUserProgressDto>> GetUserProgress()
    {
        var result = await userProgressService.GetProgressAsync();
        return ToActionResult(result);
    }

    [HttpPatch("add-minutes")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> AddMinutesAdmin([FromBody] AdjustFocusMinutesDto dto)
    {
        var result = await userProgressService.AddFocusMinutesAsync(dto.Minutes);
        return ToActionResult(result);
    }

    [HttpPatch("deduct-minutes")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> DeductMinutesAdmin([FromBody]AdjustFocusMinutesDto dto)
    {
        var result = await userProgressService.SpendFocusMinutesAsync(dto.Minutes);
        return ToActionResult(result);
    }
}
