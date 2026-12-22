using HortiBts.Api.Repositories.Farmers;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/farmer-details-by-aadhaar")]
    [ApiController]
    public class FarmerDetailsByAadhaarController(IFarmerDetailsByAadhaarRepository farmersDetailsRepository, ILogger<FarmerDetailsByAadhaarController> logger) : ControllerBase
    {
        [HttpGet("from-horti")]
        [EndpointSummary("Get farmer basic details by aadhaar from Horti database")]
        [EndpointDescription("Retrieves the basic details of a farmer using their Aadhaar number.")]
        public async Task<IActionResult> GetFarmersBasicByAadhaarDetails([FromQuery] string AadharNumber)
        {
            try
            {
                if (!DataEncoder.TryDecode(AadharNumber, out var aadhaar) || !long.TryParse(aadhaar, out var aadhaarNumber))
                    return BadRequest("Invalid Aadhaar number.");

                var result = await farmersDetailsRepository.GetFarmersDetailsByAadhaarAsync(aadhaarNumber);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving farmer basic details for Aadhaar: {AadhaarNumber}", AadharNumber);
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }
        [HttpGet("from-agri-society")]
        [EndpointSummary("Get farmer details from Agri database")]
        [EndpointDescription("Retrieves the details of a farmer using their Aadhaar number from the Agri database.")]
        public async Task<IActionResult> GetFarmersFromAgriSocietyByAadhaarDetails([FromQuery] string AadharNumber)
        {
            try
            {
                if (!DataEncoder.TryDecode(AadharNumber, out var aadhaar) || !long.TryParse(aadhaar, out var aadhaarNumber))
                    return BadRequest("Invalid Aadhaar number.");

                var result = await farmersDetailsRepository.GetFarmersDetailsFromAgriSocietyByAadhaarAsync(aadhaarNumber);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving farmer details from agri for Aadhaar: {AadhaarNumber}", AadharNumber);
                return Problem(detail: "An unexpected error occurred while processing your request.", statusCode: 500);
            }
        }
    }
}
