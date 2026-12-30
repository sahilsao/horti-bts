using HortiBts.Api.Repositories.ApplicationVerification.NewApplication;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{
    [Route("api/farmer-details-by-application-id")]
    [ApiController]
    public class FarmersDetailsByApplicationIdController(FarmersDetailsByApplicationIdRepository farmersDetailsRepository) : ControllerBase
    {
        [HttpGet("basic-details")]
        [EndpointSummary("Get farmer basic details by application ID")]
        [EndpointDescription("Retrieves the basic details of a farmer using their Unique Farmer Application ID.")]
        public async Task<IActionResult> GetFarmersBasicDetailsByApplicationId([FromQuery] int applicationId)
        {

            var result = await farmersDetailsRepository.GetFarmersBasicDetailsByApplicationIdAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("address-details")]
        [EndpointSummary("Get farmer address details by application ID")]
        [EndpointDescription("Retrieves the address details of a farmer using their Unique Farmer Application ID.")]
        public async Task<IActionResult> GetFarmersAddressDetailsByApplicationId([FromQuery] int applicationId)
        {

            var result = await farmersDetailsRepository.GetFarmersAddressDetailsByApplicationIdAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("bank-details")]
        [EndpointSummary("Get farmer bank details by application ID")]
        [EndpointDescription("Retrieves the bank details of a farmer using their Unique Farmer Application ID (ApplicationId).")]
        public async Task<IActionResult> GetFarmersBankDetailsByApplicationId([FromQuery] int applicationId)
        {

            var result = await farmersDetailsRepository.GetFarmersBankDetailsByApplicationIdAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("land-details")]
        [EndpointSummary("Get farmer land details by application ID")]
        [EndpointDescription("Retrieves the land details of a farmer using their Unique Farmer Application ID (ApplicationId).")]
        public async Task<IActionResult> GetFarmersLandDetailsByApplicationId([FromQuery] int applicationId, [FromQuery] int financialYear)
        {

            var result = await farmersDetailsRepository.GetFarmersLandDetailsByApplicationIdAsync(applicationId, financialYear);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("scheme-details")]
        [EndpointSummary("Get farmer scheme details by application ID")]
        [EndpointDescription("Retrieves the scheme details of a farmer using their Unique Farmer Application ID (ApplicationId).")]
        public async Task<IActionResult> GetFarmersSchemeDetailsByApplicationId([FromQuery] int applicationId, [FromQuery] int financialYear)
        {

            var result = await farmersDetailsRepository.GetFarmersSchemeDetailsByApplicationIdAsync(applicationId, financialYear);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("crop-details")]
        [EndpointSummary("Get farmer crop details by application ID")]
        [EndpointDescription("Retrieves the crop details of a farmer using their Unique Farmer Application ID (ApplicationId).")]
        public async Task<IActionResult> GetFarmersCropDetailsByApplicationId([FromQuery] int applicationId, [FromQuery] int financialYear)
        {

            var result = await farmersDetailsRepository.GetFarmersCropDetailsByApplicationIdAsync(applicationId, financialYear);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("application-details")]
        [EndpointSummary("Get farmer application details by application ID")]
        [EndpointDescription("Retrieves the application details of a farmer using their Unique Farmer Application ID (ApplicationId).")]
        public async Task<IActionResult> GetFarmersApplicationDetailsByApplicationId([FromQuery] int applicationId)
        {

            var result = await farmersDetailsRepository.GetFarmersApplicationDetailsByApplicationIdAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
