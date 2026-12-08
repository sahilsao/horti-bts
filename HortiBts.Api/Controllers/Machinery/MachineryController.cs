using HortiBts.Api.Repositories.Machinery;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Machinery
{
    [Route("api/machinery")]
    [ApiController]
    public class MachineryController(IMachineryRepository machineryRepository, ILogger<MachineryController> logger) : ControllerBase
    {
        [HttpGet("all-machinery")]
        [EndpointSummary("Get all machinery")]
        [EndpointDescription("Retrieves a list of all machinery available in the system.")]
        public async Task<IActionResult> GetAllMachinery()
        {
            try
            {
                var result = await machineryRepository.GetAllMachineryAsync();

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving machinery.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("machinery-category")]
        [EndpointSummary("Get machinery categories by item code")]
        [EndpointDescription("Retrieves a list of machinery categories associated with a specific item code.")]
        public async Task<IActionResult> GetMachineryCategoryByItemCode([FromQuery] int itemCode)
        {
            try
            {
                var result = await machineryRepository.GetMachineryCategoryByItemCodeAsync(itemCode);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"An error occurred while retrieving machinery categories for item code {itemCode}.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }
    }
}
