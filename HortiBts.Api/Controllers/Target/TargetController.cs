using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.Target;
using HortiBts.Shared.Dtos.Target;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Target
{
    [Route("api/target")]
    [ApiController]
    public class TargetController(TargetRepository repository, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        [HttpGet("user-targets-list")]
        [EndpointSummary("Get targets list")]
        [EndpointDescription("Retrieves the list of available targets.")]
        public async Task<ActionResult<IEnumerable<TargetDto>>> GetTargetsList()
        {

            var result = await repository.GetTargetListAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPost("save-target-data")]
        [EndpointSummary("Save a new target")]
        [EndpointDescription("Inserts a new target record.")]
        public async Task<IActionResult> SaveTarget([FromBody] AddTargetDto dto)
        {
            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.SaveTargetAsync(dto, userId, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
