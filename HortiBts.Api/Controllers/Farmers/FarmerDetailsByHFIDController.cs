using HortiBts.Api.Repositories.Farmers;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/farmer-details")]
    [ApiController]
    public class FarmerDetailsByHFIDController(FarmerDetailsByHFIDRepository farmersDetailsRepository) : ControllerBase
    {
        [HttpGet("from-farmer-society-by-hfid")]
        [EndpointSummary("Get farmer basic details by hfid from Farmer Society database")]
        [EndpointDescription("Retrieves the basic details of a farmer using their HFID.")]
        public async Task<IActionResult> GetFarmersBasicByHFIDDetails([FromQuery] int HFID)
        {

            var result = await farmersDetailsRepository.GetFarmersDetailsByHFIDAsync(HFID);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
