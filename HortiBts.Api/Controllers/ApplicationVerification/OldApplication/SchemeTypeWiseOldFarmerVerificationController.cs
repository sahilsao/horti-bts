
using HortiBts.Api.Repositories.ApplicationVerification.OldApplication;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{

    [Route("api/old-application-verification")]
    [ApiController]
    public class SchemeTypeWiseOldFarmerVerificationController(SchemeTypeWiseOldFarmerVerificationRepository repository) : ControllerBase
    {
        [HttpGet("scheme-type-wise-old-applications")]
        [EndpointSummary("Get scheme type wise district old applications")]
        [EndpointDescription("Retrieves the list of old applications for a filtered by district, sub-district, officer or village, depending on the search flag.")]
        public async Task<IActionResult> GetSchemeTypeWiseOldFarmerVerificationAsync(
            [FromQuery] int districtCode,
            [FromQuery] int subDistrictCode,
            [FromQuery] int villageCode,
            [FromQuery] int officerCode,
            [FromQuery] int schemeTypeId,
            [FromQuery] int financialYear)
        {

            var result = await repository.GetSchemeTypeWiseOldFarmerVerificationAsync(districtCode, subDistrictCode, villageCode, officerCode, schemeTypeId, financialYear);
            return Ok(result);

        }
    }
}

