using HortiBts.Api.Repositories.Reports.PreviousFY.BeneficiaryStatus;
using HortiBts.Shared.Dtos.Reports.PreviousFY.BeneficiaryStatus;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Reports.PreviousFY.BeneficiaryStatus
{
    [Route("api/reports/beneficiary/previous")]
    [ApiController]
    public class FarmerBeneficiaryStatusController(FarmerBeneficiaryStatusRepository repository) : ControllerBase
    {
        [HttpGet("distwise-farmer-status")]
        [EndpointSummary("Get beneficiary status report of district-wise farmer")]
        [EndpointDescription("Retrieves the beneficiary status report of district-wise farmer registration.")]
        public async Task<IActionResult> GetBeneficiaryStatusRptOfDistWiseFarmerAsync()
        {

            var result = await repository.GetRptOfDistWiseFarmerBeneficiaryStatusAsync();
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("blockwise-farmer-status")]
        [EndpointSummary("Get beneficiary status report of block-wise farmer")]
        [EndpointDescription("Retrieves the beneficiary status report of block-wise farmer registration.")]
        public async Task<IActionResult> GetBeneficiaryStatusRptOfBlockWiseFarmerAsync([FromQuery] int districtCode)
        {

            var result = await repository.GetRptOfBlockWiseFarmerBeneficiaryStatusAsync(districtCode);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("villagewise-farmer-status")]
        [EndpointSummary("Get beneficiary status report of village-wise farmer")]
        [EndpointDescription("Retrieves the beneficiary status report of village-wise farmer registration.")]
        public async Task<IActionResult> GetBeneficiaryStatusRptOfVillageWiseFarmerAsync([FromQuery] int subDistrictCode)
        {

            var result = await repository.GetRptOfVillageWiseFarmerBeneficiaryStatusAsync(subDistrictCode);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("farmerwise-farmer-status")]
        [EndpointSummary("Get farmer-wise farmer beneficiary status report")]
        [EndpointDescription("Retrieves the beneficiary status report of farmer-wise farmer registration. Optionally filters by status code.")]
        public async Task<IActionResult> GetBeneficiaryStatusRptOfFarmerWiseFarmerAsync([FromQuery] int villageCode, [FromQuery] int statusCode)
        {

            var result = await repository.GetRptOfFarmerWiseFarmerBeneficiaryStatusAsync(villageCode, statusCode);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }
    }
}
