using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.ApplicationVerification.NewApplication;
using HortiBts.Shared.Dtos.ApplicationVerification.NewFarmersApplication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{
    [Route("api/application-verification")]
    public class ApplicationVerificationByDDHController(ApproveRejectFarmerApplicationByDDHRepository repository, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        [HttpPost("approve-reject-by-ddh")]
        [EndpointSummary("Approve or reject a farmer application by DDH`")]
        [EndpointDescription("approves or rejects a farmer application by DDH based on the provided application ID, remark, status, IP address, and user ID.")]
        [Authorize(Roles = "District")]
        public async Task<IActionResult> ApproveRejectByDDH([FromBody] ApproveRejectNewFarmerApplicationRequestDto request)
        {

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.ApproveRejectFarmerApplicationByDDHAsync(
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