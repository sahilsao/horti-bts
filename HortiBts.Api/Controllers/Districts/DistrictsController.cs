using HortiBts.Api.Repositories.Districts;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Districts
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictsController(DistrictsRepository districtRepository) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary("Get all districts")]
        [EndpointDescription("Retrieves the list of all districts available in the system.")]
        public async Task<IActionResult> GetDistricts()
        {

            var result = await districtRepository.GetAllDistrictsAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("by-state-code")]
        [EndpointSummary("Get all districts by state code")]
        [EndpointDescription("Retrieves the list of all districts by state cod available in the system.")]
        public async Task<IActionResult> GetDistrictsByStateCode([FromQuery] int stateCode)
        {

            var result = await districtRepository.GetDistrictsByStateCodeAsync(stateCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
