
using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.Components;
using HortiBts.Shared.Dtos.Components;
using HortiBts.Shared.Dtos.Flag;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Components
{
    [Route("api/components")]
    [ApiController]
    public class ComponentsController(ComponentRepository repository, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        [HttpGet("components-list")]
        [EndpointSummary("Get components list")]
        [EndpointDescription("Retrieves the list of available components.")]
        public async Task<ActionResult<IEnumerable<ComponentDto>>> GetComponentsList()
        {

            var result = await repository.GetComponentListAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("components-list-by-scheme-id")]
        [EndpointSummary("Get components list by scheme id")]
        [EndpointDescription("Retrieves the list of available components by scheme id.")]
        public async Task<ActionResult<IEnumerable<ComponentDto>>> GetComponentsListBySchemeId([FromQuery] int schemeId)
        {

            var result = await repository.GetComponentListBySchemeIdAsync(schemeId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPost("save-component-data")]
        [EndpointSummary("Save a new component")]
        [EndpointDescription("Inserts a new component record.")]
        public async Task<IActionResult> SaveComponent([FromBody] AddComponentDto dto)
        {

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);
            var result = await repository.SaveComponentAsync(dto, userId, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPost("update-component-data")]
        [EndpointSummary("Update an existing component")]
        [EndpointDescription("Updates an existing component record.")]
        public async Task<IActionResult> UpdateComponent([FromBody] AddComponentDto dto)
        {

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.UpdateComponentAsync(dto, userId, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPatch("{id}/flag")]
        [EndpointSummary("Toggle a benefit's active status")]
        public async Task<IActionResult> UpdateFlag(int id, [FromBody] UpdateFlagDto dto)
        {

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.UpdateComponentActiveFlagAsync(id, dto.Flag, userId, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}

