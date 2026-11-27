using HortiBts.Api.Repositories.Dashboard.RHEO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Dashboard.RHEO
{
    [Route("api/dashboard/rheo")]
    [ApiController]
    public class RHEODashboardController(IRHEODashboardRepository dashboardRepository, ILogger<RHEODashboardController> logger) : ControllerBase
    {
        [HttpGet("application-registration-trend")]
        [EndpointSummary("Get application registration trend")]
        [EndpointDescription("Retrieves the application registration trend.")]
        public async Task<IActionResult> GetApplicationRegistrationTrend(
            int financialYear,
            int? districtCode = null,
            int? subDistrictCode = null,
            int? officerCode = null,
            int? villageCode = null)
        {
            try
            {
                var result = await dashboardRepository.GetApplicationRegistrationTrendAsync(
                    financialYear, districtCode, subDistrictCode, officerCode, villageCode);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving application registration trend.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("application-registration-status")]
        [EndpointSummary("Get application registration status")]
        [EndpointDescription("Retrieves the application registration status.")]
        public async Task<IActionResult> GetApplicationRegistrationStatus(
            int financialYear,
            int? districtCode = null,
            int? subDistrictCode = null,
            int? officerCode = null,
            int? villageCode = null)
        {
            try
            {
                var result = await dashboardRepository.GetApplicationRegistrationStatusAsync(
                    financialYear, districtCode, subDistrictCode, officerCode, villageCode);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving application registration status.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("application-category-count")]
        [EndpointSummary("Get application category count")]
        [EndpointDescription("Retrieves the application category count.")]
        public async Task<IActionResult> GetApplicationCategoryCount(
            int financialYear,
            int? districtCode = null,
            int? subDistrictCode = null,
            int? officerCode = null,
            int? villageCode = null)
        {
            try
            {
                var result = await dashboardRepository.GetApplicationCategoryCountAsync(
                    financialYear, districtCode, subDistrictCode, officerCode, villageCode);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving application category count.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("application-scheme-count")]
        public async Task<IActionResult> GetApplicationSchemeCount(
        int financialYear,
        int? districtCode = null,
        int? subDistrictCode = null,
        int? officerCode = null,
        int? villageCode = null)
        {
            try
            {
                var result = await dashboardRepository.GetApplicationSchemeCountAsync(
                    financialYear,
                    districtCode,
                    subDistrictCode,
                    officerCode,
                    villageCode);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving application scheme count.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }

        [HttpGet("recent-applications")]
        public async Task<IActionResult> GetRecentApplications(
        int financialYear,
        int? districtCode = null,
        int? subDistrictCode = null,
        int? officerCode = null,
        int? villageCode = null)
        {
            try
            {
                var result = await dashboardRepository.GetRecentApplicationsAsync(
                    financialYear,
                    districtCode,
                    subDistrictCode,
                    officerCode,
                    villageCode);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving recent applications.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }
    }
}
