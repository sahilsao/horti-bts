using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.ApplicationVerification.OldApplication;
using HortiBts.Shared.Dtos.ApplicationVerification.OldFarmersApplication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{
    [Route("api/old-application-verification")]
    public class OldApplicationVerificationByDDHController(ApproveRejectOldFarmerApplicationByDDHRepository repository, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        [HttpPost("approve-reject-by-ddh")]
        [EndpointSummary("Approve or reject a farmer application by DDH`")]
        [EndpointDescription("approves or rejects a farmer application by DDH based on the provided application ID, remark, status, IP address, and user ID.")]
        [Authorize(Roles = "District")]
        public async Task<IActionResult> ApproveRejectByDDH([FromBody] ApproveRejectOldFarmerApplicationRequestDto request)
        {

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.ApproveRejectOldFarmerApplicationByDDHAsync(
                request.ApplicationId,
                request.FinancialYear,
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