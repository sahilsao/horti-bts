using HortiBts.Api.Repositories.ApplicationVerification.NewApplication;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.ApplicationVerification
{
    [Route("api/district")]
    [ApiController]
    public class SchemeWiseNewBeneficiaryApplicationController(SchemeWiseNewBeneficiaryApplicationRepository repository) : ControllerBase
    {
        [HttpGet("scheme-wise-new-beneficiaries-applications")]
        [EndpointSummary("Get beneficiary list of new applications")]
        [EndpointDescription("Retrieves the list of new beneficiaries applications for a specified district, scheme, and financial year.")]
        public async Task<IActionResult> GetSchemeWiseNewBeneficiaryApplicationsAsync([FromQuery] int schemeId, [FromQuery] int districtCode, [FromQuery] int financialYear)
        {


            var result = await repository.GetSchemeWiseNewBeneficiaryApplicationsAsync(schemeId, districtCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);
        }
    }
}
