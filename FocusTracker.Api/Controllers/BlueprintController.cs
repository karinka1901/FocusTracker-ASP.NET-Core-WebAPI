using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Blueprint;
using FocusTracker.Common.Constants;
using FocusTracker.Domain.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]

public class BlueprintController(IBlueprintService blueprintService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetBlueprintDto>>> GetBlueprints()
    {
        var result = await blueprintService.GetBlueprintsAsync();
        return ToActionResult(result);
    }

    [HttpGet("{blueprintId:int}")]
    public async Task<ActionResult<GetBlueprintDto>> GetBlueprint([FromRoute] int blueprintId)
    {
        var result = await blueprintService.GetBlueprintItemAsync(blueprintId);
        return ToActionResult(result);
    }

    [HttpGet("owned")]
    public async Task<ActionResult<IEnumerable<GetUserBlueprintDto>>> GetUserBlueprints()
    {
        var result = await blueprintService.GetUserBlueprintsAsync();
        return ToActionResult(result);
    }

    [HttpGet("owned/{blueprintId:int}")]
    public async Task<ActionResult<GetUserBlueprintDto>> GetUserBlueprint([FromRoute] int blueprintId)
    {
        var result = await blueprintService.GetUserBlueprintAsync(blueprintId);
        return ToActionResult(result);
    }

    [HttpPost("{blueprintId}/purchase")]
    public async Task<ActionResult<GetUserBlueprintDto>> PostPurchaseBlueprint([FromRoute] int blueprintId)
    {
        var result = await blueprintService.PurchaseBlueprintAsync(blueprintId);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return ToActionResult(result);
    }


    [HttpDelete("{blueprintId:int}/remove")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> DeleteBlueprint([FromRoute] int blueprintId)
    {
        var result = await blueprintService.DeleteBlueprintAdminAsync(blueprintId);
        return ToActionResult(result);
    }

    [HttpPost("create")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<GetBlueprintDto>> PostBlueprint([FromBody] CreateBlueprintDto dto)
    {
        var result = await blueprintService.CreateBlueprintAdminAsync(dto);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return CreatedAtAction(
            nameof(GetBlueprint),
            new { blueprintId = result.Value!.Id },
            result.Value);

    }

    [HttpPatch("{blueprintId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> PatchBlueprint([FromRoute] int blueprintId, [FromBody] JsonPatchDocument<UpdateBlueprintDto> patchDoc)
    {
        var result = await blueprintService.UpdateBlueprintAdminAsync(blueprintId, patchDoc);

        return ToActionResult(result);
    }
}
