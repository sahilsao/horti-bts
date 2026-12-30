using HortiBts.Api.Repositories.HPMIS;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Farmers
{
    [Route("api/reports/hpmis")]
    [Tags("Farmer Details (HPMIS)")]
    [ApiController]
    public class FarmersDetailsHPMISController(FarmersDetailsHPMISRepository farmersDetailsHPMISRepository) : ControllerBase
    {
        [HttpGet("basic-details")]
        [EndpointSummary("Get farmer basic details")]
        [EndpointDescription("Retrieves the basic details of a farmer using their Application ID.")]
        public async Task<IActionResult> GetFarmersBasicDetails([FromQuery] string applicationId)
        {

            var result = await farmersDetailsHPMISRepository.GetFarmersBasicDetailsAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("application-details")]
        [EndpointSummary("Get farmer application details")]
        [EndpointDescription("Retrieves the application details of a farmer using their Unique Application ID.")]
        public async Task<IActionResult> GetFarmersApplicationDetails([FromQuery] string applicationId)
        {

            var result = await farmersDetailsHPMISRepository.GetFarmersApplicationDetailsAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }


        [HttpGet("land-details")]
        [EndpointSummary("Get farmer land details")]
        [EndpointDescription("Retrieves the land details of a farmer using their Unique Application ID.")]
        public async Task<IActionResult> GetFarmersLandDetails([FromQuery] string applicationId)
        {
            var result = await farmersDetailsHPMISRepository.GetFarmersLandDetailsAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("crop-details")]
        [EndpointSummary("Get farmer crop details")]
        [EndpointDescription("Retrieves the crop details of a farmer using their Unique Application ID.")]
        public async Task<IActionResult> GetFarmersCropDetails([FromQuery] string applicationId)
        {
            var result = await farmersDetailsHPMISRepository.GetFarmersCropDetailsAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("market-linkage-details")]
        [EndpointSummary("Get farmer market linkage details")]
        [EndpointDescription("Retrieves the market linkage details of a farmer using their Unique Application ID.")]
        public async Task<IActionResult> GetFarmersMarketLinkageDetails([FromQuery] string applicationId)
        {

            var result = await farmersDetailsHPMISRepository.GetFarmersMarketLinkageDetailsAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("scheme-details")]
        [EndpointSummary("Get farmer scheme details")]
        [EndpointDescription("Retrieves the scheme details of a farmer using their Unique Application ID.")]
        public async Task<IActionResult> GetFarmersSchemeDetails([FromQuery] string applicationId)
        {

            var result = await farmersDetailsHPMISRepository.GetFarmersSchemeDetailsAsync(applicationId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
