
using HortiBts.Api.Repositories.EndDate;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.EndDate
{
    [Route("api/end-date")]
    [ApiController]
    public class EndDateController(IEndDateRepository endDateRepository, ILogger<EndDateController> logger) : ControllerBase
    {
        [HttpGet("get-end-dates")]
        [EndpointSummary("Get end dates by type")]
        [EndpointDescription("Retrieves the list of end dates for a specific type.")]
        public async Task<IActionResult> GetEndDates([FromQuery] string type)
        {
            try
            {
                var result = await endDateRepository.GetEndDatesAsync(type);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving end dates.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("entry-open")]
        [EndpointSummary("Check if entry is open")]
        [EndpointDescription("Checks if the entry is open for a specific module.")]
        public async Task<IActionResult> IsEntryOpen([FromQuery] string module)
        {
            try
            {
                var result = await endDateRepository.IsEntryOpenAsync(module);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while checking entry status.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }            
        }
    }
}
