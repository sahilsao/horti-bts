using HortiBts.Api.Repositories.FinancialYears;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.FinancialYears
{
    [Route("api/financial-years")]
    [ApiController]
    public class FinancialYearsController(FinancialYearsRepository repository) : ControllerBase
    {
        [HttpGet("all")]
        [EndpointSummary("Get all financial years")]
        [EndpointDescription("Retrieves the all financial years.")]
        [AllowAnonymous]
        public async Task<IActionResult> GetForReport()
        {
            var result = await repository.GetFYearForReportAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }

}
