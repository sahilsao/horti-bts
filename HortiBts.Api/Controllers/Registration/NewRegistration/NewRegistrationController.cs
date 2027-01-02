using HortiBts.Api.Repositories.Registration.NewRegistration;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.NewRegistration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

namespace HortiBts.Api.Controllers.NewRegistration
{
    [Route("api/new-registration")]
    [ApiController]
    public class NewRegistrationController(NewRegistrationRepository newRegistrationRepository) : ControllerBase
    {
        [HttpGet("check-beneficiary-last-year-data")]
        [EndpointSummary("check beneficiary last year data")]
        [EndpointDescription("checks the beneficiary last year data.")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBeneficiaryHistoryCheck([FromQuery] int ufId, [FromQuery] string khasraNo, [FromQuery] string componentId, [FromQuery] string villageCode)
        {

            var result = await newRegistrationRepository.GetBeneficiaryHistoryCheckAsync(ufId, khasraNo, componentId, villageCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);
        }

        [HttpPost("submit")]
        [EndpointSummary("Saves the new registration")]
        [EndpointDescription("Saves the new registration for a current financial year.")]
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

        [HttpPost("application-detail")]
        [AllowAnonymous]
        [EnableRateLimiting("lookup")]
        [EndpointSummary("Get application detail")]
        [EndpointDescription("Returns application details after verifying the application number and Aadhaar last 4 digits.")]
        public async Task<IActionResult> GetApplicationDetail([FromBody] ApplicationDetailRequest req, [FromServices] IMemoryCache cache)
        {
            var mismatch = Result<ApplicationDetailDto>.Failure("Application number and Aadhaar digits do not match.");

            if (req.ApplicationId is not long applicationId)
                return NotFound(mismatch);

            var key = $"detail-fail:{applicationId}";
            var failures = cache.Get<int>(key);
            if (failures >= 5)
                return NotFound(Result<ApplicationDetailDto>.Failure("Too many wrong attempts. Try again after 15 minutes."));

            if (!await newRegistrationRepository.ApplicationMatchesLast4Async(applicationId, req.AadhaarLast4 ?? ""))
            {
                cache.Set(key, failures + 1, TimeSpan.FromMinutes(15));
                return NotFound(mismatch);
            }

            var result = await newRegistrationRepository.GetApplicationDetailAsync(applicationId);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }
    }
}
