using HortiBts.Api.Repositories.Registration.NewRegistration;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.NewRegistration
{
    [Route("api/new-registration")]
    [ApiController]
    public class NewRegistrationController(INewRegistrationRepository newRegistrationRepository, ILogger<NewRegistrationController> logger) : ControllerBase
    {
        [HttpGet("check-beneficiary-last-year-data")]
        [EndpointSummary("check beneficiary last year data")]
        [EndpointDescription("checks the beneficiary last year data available in the system.")]
        public async Task<IActionResult> GetBeneficiaryHistoryCheck([FromQuery] string khasraNo, [FromQuery] string componentId, [FromQuery] string villageCode)
        {
            try
            {
                var result = await newRegistrationRepository.GetBeneficiaryHistoryCheckAsync(khasraNo, componentId, villageCode);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while checking beneficiary last year data");
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }
    }
}
