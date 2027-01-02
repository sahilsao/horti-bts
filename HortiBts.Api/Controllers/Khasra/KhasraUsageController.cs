using HortiBts.Api.Repositories.Khasra;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Khasra
{
    [Route("api/farmer-details")]
    [ApiController]
    [AllowAnonymous]
    public class KhasraUsageController(KhasraUsageRepository _khasraUsageRepository) : ControllerBase
    {
        [HttpGet("khasra-usage-for-backlog-registration")]
        [EndpointSummary("Get Khasra Usage Details for backlog registration")]
        [EndpointDescription("Retrieves the khasra usage details for backlog registration.")]
        public async Task<IActionResult> GetKhasraUsageForBacklogRegistration([FromQuery] int villageCode, [FromQuery] string khasraNo, [FromQuery] int financialYear)
        {

            var khasra = khasraNo.Replace('-', '/');
            var result = await _khasraUsageRepository.GetKhasraUsageForBacklogRegistrationAsync(villageCode, khasra, financialYear);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("khasra-usage-for-new-registration")]
        [EndpointSummary("Get Khasra Usage Details for new registration")]
        [EndpointDescription("Retrieves the khasra usage details for new registration.")]
        public async Task<IActionResult> GetKhasraUsageForNewRegistration([FromQuery] int villageCode, [FromQuery] string khasraNo, [FromQuery] int financialYear)
        {

            var khasra = khasraNo.Replace('-', '/');
            var result = await _khasraUsageRepository.GetKhasraUsageForNewRegistrationAsync(villageCode, khasra, financialYear);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }

}
