using System;
using HortiBts.Api.Repositories.Registration.BacklogRegistration;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Registration.BacklogRegistration
{
    [Route("api/farmers-land-details-by-hfid")]
    [ApiController]
    public class FarmerLandDetailsByHFIDController(IFarmerLandDetailsByHFIDRepository _farmerLandDetailsByHFIDRepository, ILogger<FarmerLandDetailsByHFIDController> logger) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary("Get Farmer Land Details by HFID")]
        [EndpointDescription("Retrieves the farmer land details by HFID available in the system.")]
        public async Task<IActionResult> GetFarmerLandDetailsByHFID([FromQuery] int hfId, [FromQuery] int officerCode, [FromQuery] int financialYear, [FromQuery] string villageType)
        {
            try
            {
                var result = await _farmerLandDetailsByHFIDRepository.GetFarmersLandDetailsByHFIDAsync(hfId, officerCode, financialYear, villageType);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving farmer land details by HFID.");
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }
    }

}
