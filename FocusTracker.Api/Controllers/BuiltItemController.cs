using FocusTracker.Application.Contracts;
using FocusTracker.Application.DTOs.BuiltItem;
using FocusTracker.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BuiltItemController(IBuiltItemService itemService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetBuiltItemDto>>> GetBuiltItems()
    {
        var result = await itemService.GetBuiltItemsAsync();
        return ToActionResult(result);
    }

    [HttpGet("{itemId:int}")]
    public async Task<ActionResult<GetBuiltItemDto>> GetBuiltItem([FromRoute] int itemId)
    {
        var result = await itemService.GetBuiltItemByIdAsync(itemId);
        return ToActionResult(result);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<GetBuiltItemDto>> PostBuiltItem([FromBody] CreateBuiltItemDto createDto)
    {
        var result = await itemService.CreateBuiltItemAsync(createDto);

        if (!result.IsSuccess)
            return ToActionResult(result);

        return CreatedAtAction(
            nameof(GetBuiltItemDto),
            new { builtItemId = result.Value!.Id },
            result.Value);
    }

    [HttpPatch("{itemId:int}/place")]
    public async Task<ActionResult> PatchPlaceBuiltItem([FromRoute] int itemId)
    {
        var result = await itemService.PlaceBuiltItemAsync(itemId);
        return ToActionResult(result);
    }


    [HttpPatch("{itemId:int}/remove")]
    public async Task<ActionResult> PatchRemoveBuiltItem([FromRoute] int itemId)
    {
        var result = await itemService.RemoveBuiltItemAsync(itemId);
        return ToActionResult(result);
    }

    [HttpDelete("{itemId:int}/delete")]
    public async Task<ActionResult> DeleteBuiltItemByAsync(int itemId)
    {
        var result = await itemService.DeleteBuiltItemByAsync(itemId);
        return ToActionResult(result);
    }
}
