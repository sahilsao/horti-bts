using HortiBts.Api.Repositories.Reports.Component;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Reports.Component
{
    [Route("api/reports")]
    [ApiController]
    public class BacklogYearlyComponentWiseRegistrationController(BacklogYearlyComponentWiseRegistrationRepository repository) : ControllerBase
    {
        [HttpGet("backlog/component-wise-farmer-registration")]
        public async Task<IActionResult> GetComponentWiseFarmerRegistration([FromQuery] ComponentWiseReportFilterDto filter)
        {

            var result = await repository.GetYearlyRptOfComponentWiseFarmerRegistrationAsync(filter);
            return Ok(result);

        }
    }
}
