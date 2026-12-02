using HortiBts.Api.Repositories.Farmers;
using HortiBts.Shared.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/farmer-details")]
    [ApiController]
    public class FarmerDetailsFromAgriSocietyByUFIDController(IFarmerDetailsFromAgriSocietyByUFIDRepository farmersDetailsRepository, ILogger<FarmerDetailsFromAgriSocietyByUFIDController> logger) : ControllerBase
    {
        [HttpGet("from-agri-society-by-ufid")]
        [EndpointSummary("Get farmer basic details by ufid from Agri database")]
        [EndpointDescription("Retrieves the basic details of a farmer using their UFID.")]
        public async Task<IActionResult> GetFarmersBasicByUFIDDetails([FromQuery] int UFID)
        {
            try
            {
                var result = await farmersDetailsRepository.GetFarmersDetailsFromAgriSocietyByUFIDAsync(UFID);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving farmer basic details for UFID: {UFID}", UFID);
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }
    }
}
