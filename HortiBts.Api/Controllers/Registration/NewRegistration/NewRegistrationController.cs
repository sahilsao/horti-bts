using HortiBts.Api.Repositories.Registration.NewRegistration;
using HortiBts.Shared.Dtos.Registration.NewRegistration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HortiBts.Api.Controllers.NewRegistration
{
    [Route("api/new-registration")]
    [ApiController]
    public class NewRegistrationController(INewRegistrationRepository newRegistrationRepository, ILogger<NewRegistrationController> logger) : ControllerBase
    {
        [HttpGet("check-beneficiary-last-year-data")]
        [EndpointSummary("check beneficiary last year data")]
        [EndpointDescription("checks the beneficiary last year data available in the system.")]
        public async Task<IActionResult> GetBeneficiaryHistoryCheck([FromQuery] int ufId, [FromQuery] string khasraNo, [FromQuery] string componentId, [FromQuery] string villageCode)
        {
            try
            {
                var result = await newRegistrationRepository.GetBeneficiaryHistoryCheckAsync(ufId, khasraNo, componentId, villageCode);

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

        [HttpPost("submit")]
        [AllowAnonymous]
        public async Task<IActionResult> Submit([FromBody] SubmitApplicationRequest request)
        {
            if (!DataEncoder.TryDecode(request.AadhaarNo, out var aadhaar) ||
                !DataEncoder.TryDecode(request.AccountNo, out var accountNo) ||
                !DataEncoder.TryDecode(request.IfscCode, out var ifscCode))
            {
                return BadRequest("Invalid encrypted request data.");
            }

            request.AadhaarNo = aadhaar;
            request.AccountNo = accountNo;
            request.IfscCode = ifscCode;

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
            var result = await newRegistrationRepository.SubmitApplicationAsync(request, ip, HttpContext.RequestAborted);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
