using HortiBts.Api.Repositories.Khasra;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Khasra
{
    [Route("api/farmer-details")]
    [ApiController]
    public class KhasraUsageController(IKhasraUsageRepository _khasraUsageRepository, ILogger<KhasraUsageController> logger) : ControllerBase
    {
        [HttpGet("khasra-usage-for-backlog-registration")]
        [EndpointSummary("Get Khasra Usage Details for backlog registration")]
        [EndpointDescription("Retrieves the khasra usage details for backlog registration available in the system.")]
        public async Task<IActionResult> GetKhasraUsageForBacklogRegistration([FromQuery] int villageCode, [FromQuery] string khasraNo, [FromQuery] int financialYear)
        {
            try
            {
                var khasra = khasraNo.Replace('-', '/');
                var result = await _khasraUsageRepository.GetKhasraUsageForBacklogRegistrationAsync(villageCode, khasra, financialYear);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving khasra usage details.");
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }

        [HttpGet("khasra-usage-for-new-registration")]
        [EndpointSummary("Get Khasra Usage Details for new registration")]
        [EndpointDescription("Retrieves the khasra usage details for new registration available in the system.")]
        public async Task<IActionResult> GetKhasraUsageForNewRegistration([FromQuery] int villageCode, [FromQuery] string khasraNo, [FromQuery] int financialYear)
        {
            try
            {
                var khasra = khasraNo.Replace('-', '/');
                var result = await _khasraUsageRepository.GetKhasraUsageForNewRegistrationAsync(villageCode, khasra, financialYear);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving khasra usage details.");
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }
    }

}
