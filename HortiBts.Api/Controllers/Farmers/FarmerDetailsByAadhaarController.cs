using HortiBts.Api.Repositories.Farmers;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/farmer-details-by-aadhaar")]
    [ApiController]
    public class FarmerDetailsByAadhaarController(FarmerDetailsByAadhaarRepository farmersDetailsRepository) : ControllerBase
    {
        [HttpGet("from-horti")]
        [EndpointSummary("Get farmer basic details by aadhaar from Horti database")]
        [EndpointDescription("Retrieves the basic details of a farmer using their Aadhaar number.")]
        public async Task<IActionResult> GetFarmersBasicByAadhaarDetails([FromQuery] string AadharNumber)
        {

            if (!DataEncoder.TryDecode(AadharNumber, out var aadhaar) || !long.TryParse(aadhaar, out var aadhaarNumber))
                return BadRequest("Invalid Aadhaar number.");

            var result = await farmersDetailsRepository.GetFarmersDetailsByAadhaarAsync(aadhaarNumber);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
        [HttpGet("from-agri-society")]
        [EndpointSummary("Get farmer details from Agri database")]
        [EndpointDescription("Retrieves the details of a farmer using their Aadhaar number from the Agri database.")]
        public async Task<IActionResult> GetFarmersFromAgriSocietyByAadhaarDetails([FromQuery] string AadharNumber)
        {

            if (!DataEncoder.TryDecode(AadharNumber, out var aadhaar) || !long.TryParse(aadhaar, out var aadhaarNumber))
                return BadRequest("Invalid Aadhaar number.");

            var result = await farmersDetailsRepository.GetFarmersDetailsFromAgriSocietyByAadhaarAsync(aadhaarNumber);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
