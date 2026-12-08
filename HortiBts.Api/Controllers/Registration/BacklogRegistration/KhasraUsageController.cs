using HortiBts.Api.Repositories.Registration.BacklogRegistration;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Registration.BacklogRegistration
{
    [Route("api/farmer-details")]
    [ApiController]
    public class KhasraUsageController(IKhasraUsageRepository _khasraUsageRepository, ILogger<KhasraUsageController> logger) : ControllerBase
    {
        [HttpGet("khasra-usage")]
        [EndpointSummary("Get Khasra Usage Details")]
        [EndpointDescription("Retrieves the khasra usage details available in the system.")]
        public async Task<IActionResult> GetKhasraUsage([FromQuery] int villageCode, [FromQuery] string khasraNo, [FromQuery] int financialYear)
        {
            try
            {
                var khasra = khasraNo.Replace('-', '/');
                var result = await _khasraUsageRepository.GetKhasraUsageAsync(villageCode, khasra, financialYear);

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
