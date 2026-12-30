using HortiBts.Api.Repositories.Farmers;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/farmers-land-details-by-hfid")]
    [ApiController]
    public class FarmerLandDetailsByHFIDController(FarmerLandDetailsByHFIDRepository _farmerLandDetailsByHFIDRepository) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary("Get Farmer Land Details by HFID")]
        [EndpointDescription("Retrieves the farmer land details by HFID available in the system.")]
        public async Task<IActionResult> GetFarmerLandDetailsByHFID([FromQuery] int hfId, [FromQuery] int officerCode, [FromQuery] int financialYear, [FromQuery] string villageType)
        {

            var result = await _farmerLandDetailsByHFIDRepository.GetFarmersLandDetailsByHFIDAsync(hfId, officerCode, financialYear, villageType);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }

}
