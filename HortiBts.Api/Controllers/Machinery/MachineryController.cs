using HortiBts.Api.Repositories.Machinery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Machinery
{
    [Route("api/machinery")]
    [ApiController]
    [AllowAnonymous]
    public class MachineryController(MachineryRepository machineryRepository) : ControllerBase
    {
        [HttpGet("all-machinery")]
        [EndpointSummary("Get all machinery")]
        [EndpointDescription("Retrieves a list of all machinery.")]
        public async Task<IActionResult> GetAllMachinery()
        {

            var result = await machineryRepository.GetAllMachineryAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("machinery-category")]
        [EndpointSummary("Get machinery categories by item code")]
        [EndpointDescription("Retrieves a list of machinery categories associated with a specific item code.")]
        public async Task<IActionResult> GetMachineryCategoryByItemCode([FromQuery] int itemCode)
        {

            var result = await machineryRepository.GetMachineryCategoryByItemCodeAsync(itemCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
