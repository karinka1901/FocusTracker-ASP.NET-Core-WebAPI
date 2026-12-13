using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Decorations;
using FocusTracker.Common.Constants;
using FocusTracker.Common.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace FocusTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]

public class DecorationController(IDecorationService decorationService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetDecorationDto>>> GetDecorations()
    {
        var result = await decorationService.GetDecorationsAsync();
        return ToActionResult(result);
    }

    [HttpGet("{decorId:int}")]
    public async Task<ActionResult<GetDecorationDto>> GetDecoration([FromRoute]int decorId)
    {
        var result = await decorationService.GetDecorationItemAsync(decorId);
        return ToActionResult(result);
    }

    [HttpGet("owned")]
    public async Task<ActionResult<IEnumerable<GetUserDecorationDto>>> GetUserDecorations()
    {
        var result = await decorationService.GetUserDecorationsAsync();
        return ToActionResult(result);
    }

    [HttpPost("{decorId}/purchase")]
    public async Task<ActionResult<GetUserDecorationDto>> PostPurchaseDecoration(int decorId)
    {
        var result = await decorationService.PurchaseDecorationAsync(decorId);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return ToActionResult(result);
    }

    [HttpPatch("{decorId:int}/place")]
    public async Task<ActionResult<GetUserDecorationDto>> PatchPlaceDecoration([FromRoute]int decorId)
    {
        var result = await decorationService.PlaceDecorationAsync(decorId);
        return ToActionResult(result);
    }


    [HttpPatch("{decorId:int}/remove")]
    public async Task<ActionResult<GetUserDecorationDto>> PatchRemoveDecoration([FromRoute] int decorId)
    {
        var result = await decorationService.RemoveDecorationAsync(decorId);
        return ToActionResult(result);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<GetDecorationDto>> PostDecoration([FromBody] CreateDecorationDto dto)
    {
        var result = await decorationService.CreateDecorationAsync(dto);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return CreatedAtAction(
            nameof(GetDecoration),
            new { decorId = result.Value!.Id },
            result.Value);

    }

    [HttpPatch("{decorId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> PatchDecoration([FromRoute] int decorId, [FromBody] JsonPatchDocument<UpdateDecorationDto> patchDoc)
    {
        var result = await decorationService.UpdateDecorationAsync(decorId, patchDoc);

        return ToActionResult(result);
    }
}
