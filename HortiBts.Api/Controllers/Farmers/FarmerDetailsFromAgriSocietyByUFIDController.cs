using HortiBts.Api.Repositories.Farmers;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/farmer-details")]
    [ApiController]
    public class FarmerDetailsFromAgriSocietyByUFIDController(FarmerDetailsFromAgriSocietyByUFIDRepository farmersDetailsRepository) : ControllerBase
    {
        [HttpGet("from-agri-society-by-ufid")]
        [EndpointSummary("Get farmer basic details by ufid from Agri database")]
        [EndpointDescription("Retrieves the basic details of a farmer using their UFID.")]
        public async Task<IActionResult> GetFarmersBasicByUFIDDetails([FromQuery] int UFID)
        {

            var result = await farmersDetailsRepository.GetFarmersDetailsFromAgriSocietyByUFIDAsync(UFID);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
