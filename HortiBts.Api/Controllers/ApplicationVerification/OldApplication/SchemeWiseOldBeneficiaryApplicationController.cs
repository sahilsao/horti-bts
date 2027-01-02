using HortiBts.Api.Repositories.ApplicationVerification.OldApplication;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{
    [Route("api/old-application-verification")]
    [ApiController]
    public class SchemeWiseOldBeneficiaryApplicationController(SchemeWiseOldBeneficiaryApplicationRepository repository) : ControllerBase
    {


        [HttpGet("scheme-wise-old-beneficiaries-applications")]
        [EndpointSummary("Get beneficiary list of old applications")]
        [EndpointDescription("Retrieves the list of old beneficiaries applications for a specified district, scheme, and financial year.")]
        public async Task<IActionResult> GetSchemeWiseOldBeneficiaryApplicationsAsync([FromQuery] int schemeId, [FromQuery] int districtCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetSchemeWiseOldBeneficiaryApplicationsAsync(schemeId, districtCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }
    }
}
