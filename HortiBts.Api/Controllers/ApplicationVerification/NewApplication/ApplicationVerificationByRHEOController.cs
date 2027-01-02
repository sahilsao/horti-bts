using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.ApplicationVerification.NewApplication;
using HortiBts.Shared.Dtos.ApplicationVerification.NewFarmersApplication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{
    [Route("api/application-verification")]
    public class ApplicationVerificationByRHEOController(ApproveRejectFarmerApplicationByRHEORepository repository, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        [HttpPost("approve-reject-by-rheo")]
        [EndpointSummary("Approve or reject a farmer application by RHEO`")]
        [EndpointDescription("approves or rejects a farmer application by RHEO based on the provided application ID, remark, status, IP address, and user ID.")]
        [Authorize(Roles = "RHEO")]
        public async Task<IActionResult> ApproveRejectByRHEO([FromBody] ApproveRejectNewFarmerApplicationRequestDto request)
        {

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.ApproveRejectFarmerApplicationByRHEOAsync(
                request.ApplicationId,
                request.Status,
                request.Remark,
                clientIp,
                userId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}