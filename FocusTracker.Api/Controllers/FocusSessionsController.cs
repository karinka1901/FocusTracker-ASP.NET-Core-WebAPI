using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.FocusSession;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FocusSessionController(IFocusSessionService focusSessionService) : BaseApiController
    {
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


        [HttpDelete]
        public async Task<ActionResult> DeleteTask()
        {
            var result = await focusSessionService.EndSessionAsync();
            return ToActionResult(result);
        }

    }
}
