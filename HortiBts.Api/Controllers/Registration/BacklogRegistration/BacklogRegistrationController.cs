using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.EndDate;
using HortiBts.Api.Repositories.Registration.BacklogRegistration;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.BacklogRegistration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Registration.BacklogRegistration
{
    [ApiController]
    [Route("api/backlog-registration")]
    [Authorize(Roles = "RHEO")]
    public class BacklogRegistrationController(
    IBacklogRegistrationRepository repo,
    IEndDateRepository endDates,
    IHttpContextAccessor httpContextAccessor,
    ILogger<BacklogRegistrationController> logger) : ControllerBase
    {
        [HttpPost("land-records")]
        public async Task<IActionResult> SaveLandRecords([FromBody] SaveLandRecordsRequest request)
        {
            // 1. Basic validation
            if (request.HfId <= 0 || request.UfId <= 0 || request.FdId <= 0
                || request.VillageCode <= 0 || request.FinancialYear <= 0
                || request.Records is null || request.Records.Count == 0
                || string.IsNullOrWhiteSpace(request.SearchedKhasraNo))
            {
                return Ok(Result<bool>.Failure("Invalid request."));
            }

            if (request.Records.Any(r => string.IsNullOrWhiteSpace(r.KhasraNo) || r.FarmSize <= 0))
                return Ok(Result<bool>.Failure("Invalid land record."));

            // 2. Officer id from the token, never from the client
            var userId = User.Identity?.Name! ?? "0";

            // 3. Entry window still open? (same check as the client, enforced here)
            var entryStatus = await endDates.IsEntryOpenAsync("HR");
            if (!entryStatus.IsSuccess || entryStatus.Data != true)
                return Ok(Result<bool>.Failure("The time to enter horticulture farmers has ended."));

            // 4. Save
            var ip = IpAddressHelper.GetClientIp(httpContextAccessor);
            var result = await repo.SaveLandRecordsAsync(request, userId, ip);

            if (!result.IsSuccess)
                logger.LogWarning("Land save failed for hf {HfId}: {Error}", request.HfId, result.Error);

            return Ok(result);
        }

        [HttpPost("save-horti-details")]
        public async Task<IActionResult> SaveHortiDetails([FromBody] SaveHortiDetailsRequest request)
        {
            if (request.HfId <= 0 || request.UfId <= 0 || request.FdId <= 0
                || request.Schemes.Count == 0 || request.Crops.Count == 0)
                return Ok(Result<bool>.Failure("Invalid request."));

            var insertedBy = User.Identity?.Name! ?? "0";
            var remoteIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            // take the officer id and IP exactly as your SaveLandRecords action does
            var result = await repo.SaveHortiDetailsAsync(request, insertedBy, remoteIp);
            return Ok(result);
        }
    }
}
