using HortiBts.Api.Repositories.Reports.Scheme;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Reports.Scheme
{
    [Route("api/reports")]
    [ApiController]
    public class BacklogYearlySchemeWiseRegistrationController(BacklogYearlySchemeWiseRegistrationRepository repository) : ControllerBase
    {
        [HttpGet("backlog/scheme-wise-farmer-registration")]
        [EndpointSummary("Get yearly report of scheme-wise farmer registration")]
        [EndpointDescription("Retrieves the yearly report of blschemeock-wise farmer registration for a specified financial year.")]

        public async Task<IActionResult> GetSchemeWiseFarmerRegistration([FromQuery] SchemeWiseReportFilterDto filter)
        {
            var result = await repository.GetYearlyRptOfSchemeWiseFarmerRegistrationAsync(filter);
            return Ok(result);

        }
    }
}
