using HortiBts.Api.Repositories.ApplicationVerification.NewApplication;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{
    [Route("api/district")]
    [ApiController]
    public class SchemeTypeWiseNewFarmerVerificationController(SchemeTypeWiseNewFarmerVerificationRepository repository) : ControllerBase
    {
        [HttpGet("scheme-type-wise-new-applications")]
        [EndpointSummary("Get scheme type wise new district applications")]
        [EndpointDescription("Retrieves the list of new applications for a specified district, scheme type, and financial year.")]
        public async Task<IActionResult> GetSchemeTypeWiseNewDistrictApplicationsAsync([FromQuery] int schemeTypeId, [FromQuery] int districtCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetSchemeTypeWiseNewDistrictApplicationsAsync(schemeTypeId, districtCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);
        }
    }
}
