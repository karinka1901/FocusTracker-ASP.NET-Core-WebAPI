using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.Blueprint;
using FocusTracker.Common.Constants;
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

    [HttpPost("{blueprintId}/purchase")]
    public async Task<ActionResult<GetUserBlueprintDto>> PostPurchaseBlueprint(int blueprintId)
    {
        var result = await blueprintService.PurchaseBlueprintAsync(blueprintId);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return ToActionResult(result);
    }

    [HttpPatch("{blueprintId:int}/place")]
    public async Task<ActionResult<GetUserBlueprintDto>> PatchPlaceBlueprint([FromRoute] int blueprintId)
    {
        var result = await blueprintService.PlaceBlueprintAsync(blueprintId);
        return ToActionResult(result);
    }


    [HttpPatch("{blueprintId:int}/remove")]
    public async Task<ActionResult<GetUserBlueprintDto>> PatchRemoveBlueprint([FromRoute] int blueprintId)
    {
        var result = await blueprintService.RemoveBlueprintAsync(blueprintId);
        return ToActionResult(result);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<GetBlueprintDto>> PostBlueprint([FromBody] CreateBlueprintDto dto)
    {
        var result = await blueprintService.CreateBlueprintsAsync(dto);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return CreatedAtAction(
            nameof(GetBlueprint),
            new { blueprintId = result.Value!.Id },
            result.Value);

    }

    [HttpPatch("{blueprintId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> PatchBlueprint([FromRoute] int blueprintId, [FromBody] JsonPatchDocument<UpdateBlueprintto> patchDoc)
    {
        var result = await blueprintService.UpdateBlueprintAsync(blueprintId, patchDoc);

        return ToActionResult(result);
    }
}
