using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.MIDHComponents;
using HortiBts.Shared.Dtos.Flag;
using HortiBts.Shared.Dtos.MIDHComponents;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.MIDHComponent;

[ApiController]
[Route("api/midh-sub-components")]
public class MIDHSubComponentController(MIDHSubComponentRepository repository, IHttpContextAccessor httpContextAccessor) : ControllerBase
{

    [HttpGet("midh-sub-components-list")]
    [EndpointSummary("Get MIDH sub components list")]
    [EndpointDescription("Retrieves the list of available MIDH sub components ")]
    public async Task<ActionResult<IEnumerable<MIDHSubComponentDto>>> GetMIDHSubComponentsList()
    {

        var result = await repository.GetMIDHSubComponentListAsync();

        if (!result.IsSuccess)
            return Problem(detail: result.Error, statusCode: 500);

        return Ok(result);

    }


    [HttpPost("save-midh-sub-component-data")]
    [EndpointSummary("Save a new midh sub component")]
    [EndpointDescription("Inserts a new midh sub component record.")]
    public async Task<IActionResult> SaveMIDHSubComponentData([FromBody] AddMIDHSubComponentDto dto)
    {
        var userId = User.Identity?.Name ?? "0";
        var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);


        var result = await repository.SaveMIDHSubComponentAsync(dto, userId, clientIp);

        if (!result.IsSuccess)
            return Problem(detail: result.Error, statusCode: 500);

        return Ok(result); // new scheme_id

    }

    [HttpPost("update-midh-sub-component-data")]
    [EndpointSummary("Update an existing midh sub component")]
    [EndpointDescription("Updates a midh sub component record.")]
    public async Task<IActionResult> UpdateMIDHSubComponentData([FromBody] AddMIDHSubComponentDto dto)
    {
        var userId = User.Identity?.Name ?? "0";
        var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);


        var result = await repository.UpdateMIDHSubComponentAsync(dto, userId, clientIp);

        if (!result.IsSuccess)
            return Problem(detail: result.Error, statusCode: 500);

        return Ok(result);

    }

    [HttpPatch("{subComponentId}/active-flag")]
    [EndpointSummary("Toggle a midh sub component 's active flag")]
    [EndpointDescription("Toggles the active flag for a specific midh sub component .")]
    public async Task<IActionResult> UpdateMIDHSubComponentActiveFlag(int subComponentId, [FromBody] UpdateFlagDto dto)
    {
        var userId = User.Identity?.Name ?? "0";
        var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);
        var result = await repository.UpdateMIDHSubComponentActiveFlagAsync(subComponentId, dto.Flag, userId, clientIp);

        if (!result.IsSuccess)
            return Problem(detail: result.Error, statusCode: 500);

        return Ok(result);

    }
}
