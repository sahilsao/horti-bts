using HortiBts.Api.Repositories.Dashboard.Admin;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Dashboard.Admin
{
    [Route("api/dashboard/admin")]
    [ApiController]
    public class AdminDashboardController(IAdminDashboardRepository dashboardRepository, ILogger<AdminDashboardController> logger) : ControllerBase
    {
        [HttpGet("get-tot-rheo-count")]
        [EndpointSummary("Get total RHEO count")]
        [EndpointDescription("Retrieves the total number of RHEO users registered in the system.")]
        public async Task<IActionResult> GetTotRheoCount()
        {
            try
            {
                var result = await dashboardRepository.GetTotRHEOCountAsync();

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving total RHEO count.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("get-tot-reg-farmers-count")]
        [EndpointSummary("Get total registered farmers count")]
        [EndpointDescription("Retrieves the total number of farmers registered in the system.")]
        public async Task<IActionResult> GetTotRegFarmersCount()
        {
            try
            {
                var result = await dashboardRepository.GetTotRegFarmersCountAsync();

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving total registered farmers count.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("get-tot-reg-backlog-farmers-count")]
        [EndpointSummary("Get total backlog farmers count")]
        [EndpointDescription("Retrieves the total number of backlog farmers registered for the specified financial year.")]
        public async Task<IActionResult> GetTotRegBacklogFarmersCount([FromQuery] string finYear)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(finYear))
                    return Problem(detail: "finYear query parameter is required.", statusCode: 400);

                var result = await dashboardRepository.GetTotRegBacklogFarmersCountAsync(finYear);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving total backlog farmers count.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("get-application-dashboard")]
        [EndpointSummary("Get application dashboard")]
        [EndpointDescription("Retrieves application statistics for the specified financial year, including total applications, RHEO approvals, DDH approvals, and state-sponsored and central-sponsored applications.")]
        public async Task<IActionResult> GetApplicationDashboard([FromQuery] string finYear)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(finYear))
                {
                    return Problem(detail: "finYear query parameter is required.", statusCode: 400);
                }

                var result = await dashboardRepository.GetApplicationDashboardAsync(finYear);

                if (!result.IsSuccess)
                {
                    return Problem(detail: result.Error, statusCode: 500);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving application dashboard.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }
    }
}