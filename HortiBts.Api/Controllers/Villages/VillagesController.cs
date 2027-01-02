using HortiBts.Api.Repositories.Villages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HortiBts.Api.Controllers.Villages
{
    [Route("api/[controller]")]
    [ApiController]
    public class VillagesController(VillagesRepository villagesRepository) : ControllerBase
    {
        [HttpGet("villages-from-sub-district")]
        [EndpointSummary("Get all villages from selected sub-district")]
        [EndpointDescription("Retrieves the list of all villages of the selected sub-district.")]
        [AllowAnonymous]
        public async Task<IActionResult> GetVillages([FromQuery] string SubDistrictCode)
        {
            var result = await villagesRepository.GetVillagesAsync(SubDistrictCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("villages-for-rheo")]
        [EndpointSummary("Get all villages for rheo from selected sub-district")]
        [EndpointDescription("Retrieves the list of all villages for rheo of the selected sub-district.")]
        [Authorize]
        public async Task<IActionResult> GetVillagesForRheo([FromQuery] int DepartmentCode, [FromQuery] string SubDistrictCode)
        {

            var result = await villagesRepository.GetVillagesForRHEOAsync(DepartmentCode, SubDistrictCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
