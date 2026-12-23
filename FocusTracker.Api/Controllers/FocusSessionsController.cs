using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Common.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FocusSessionController(IFocusSessionService focusSessionService) : BaseApiController
{

    [HttpGet("active-session")]
    public async Task<ActionResult<GetFocusSessionDto>> GetActiveSessiionc([FromQuery] string tabId)
    {
        var result = await focusSessionService.GetActiveSessiionAsync(tabId);
        return ToActionResult(result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetFocusSessionsDto>>> GetFocusSessions()
    {
        var result = await focusSessionService.GetFocusSessionsAsync();

        return ToActionResult(result);
    }

    [HttpGet("{sessionId:int}")]
    public async Task<ActionResult<GetFocusSessionDto>> GetFocusSession([FromRoute] int sessionId)
    {
        var result = await focusSessionService.GetFocusSessionAsync(sessionId);

        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<GetFocusSessionDto>> PostFocusSession([FromBody]CreateFocusSessionDto createSessionDto)
    {
        var result = await focusSessionService.CreateSessionAsync(createSessionDto);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return CreatedAtAction(
            nameof(GetFocusSession),
            new { sessionId = result.Value!.Id },
            result.Value);
    }


    [HttpDelete("end-session")]
    public async Task<ActionResult> DeleteSession()
    {
        var result = await focusSessionService.EndSessionAsync();
        return ToActionResult(result);
    }

    [HttpDelete("abandon-session")]
    public async Task<ActionResult<GetFocusSessionDto>> AbandonSession()
    {
        var result = await focusSessionService.AbandonSessionAsync();
        return ToActionResult(result);
    }

    [HttpDelete("complete-session")]
    public async Task<ActionResult<GetFocusSessionDto>> CompleteSession()
    {
        var result = await focusSessionService.CompleteSessionAsync();
        return ToActionResult(result);
    }

    [HttpDelete("tab-closed")]
    public async Task<ActionResult> AbandonSessionOnTabClose([FromQuery] string tabId)
    {
        var result = await focusSessionService.AbandonSessionOnTabCloseAsync(tabId);
        return ToActionResult(result);
    }

}
