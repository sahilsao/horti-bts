using HortiBts.Api.Repositories.Farmers;
using HortiBts.Shared.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/farmer-details")]
    [ApiController]
    public class FarmerDetailsByHFIDController(IFarmerDetailsByHFIDRepository farmersDetailsRepository, ILogger<FarmerDetailsByHFIDController> logger) : ControllerBase
    {
        [HttpGet("from-farmer-society-by-hfid")]
        [EndpointSummary("Get farmer basic details by hfid from Farmer Society database")]
        [EndpointDescription("Retrieves the basic details of a farmer using their HFID.")]
        public async Task<IActionResult> GetFarmersBasicByHFIDDetails([FromQuery] int HFID)
        {
            try
            {
                var result = await farmersDetailsRepository.GetFarmersDetailsByHFIDAsync(HFID);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving farmer basic details for HFID: {HFID}", HFID);
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }
    }
}
