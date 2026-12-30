using HortiBts.Api.Repositories.Registration.NewRegistration;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.NewRegistration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HortiBts.Api.Controllers.NewRegistration
{
    [Route("api/new-registration")]
    [ApiController]
    public class NewRegistrationController(NewRegistrationRepository newRegistrationRepository) : ControllerBase
    {
        [HttpGet("check-beneficiary-last-year-data")]
        [EndpointSummary("check beneficiary last year data")]
        [EndpointDescription("checks the beneficiary last year data available in the system.")]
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

        [HttpGet("application-detail/{applicationId:long}")]
        [EndpointSummary("Gets the application detail for specified application id")]
        [EndpointDescription("Gets the application detail for specified application id.")]
        [AllowAnonymous]
        public async Task<IActionResult> GetApplicationDetail(long applicationId)
        {
            var result = await newRegistrationRepository.GetApplicationDetailAsync(applicationId);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost("application-detail")]
        [EndpointSummary("Gets the application detail for specified application id with aadhaar for verification")]
        [EndpointDescription("Gets the application detail for specified application id with aadhaar for verification.")]
        [AllowAnonymous]
        public async Task<IActionResult> GetApplicationDetail([FromBody] ApplicationDetailRequest req)
        {
            var allowed = await newRegistrationRepository
                .ApplicationMatchesLast4Async(req.ApplicationId!.Value, req.AadhaarLast4 ?? "");

            if (!allowed)
                return NotFound(Result<ApplicationDetailDto>.Failure("Application number and Aadhaar digits do not match."));

            var result = await newRegistrationRepository.GetApplicationDetailAsync(req.ApplicationId!.Value);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }
    }
}
