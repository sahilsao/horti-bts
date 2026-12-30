using HortiBts.Api.Repositories.Reports.PreviousFY.BacklogYearly;
using HortiBts.Shared.Dtos.Reports.PreviousFY.BacklogYearly;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Reports.PreviousFY.BacklogYearly
{
    [Route("api/reports/backlog/previous")]
    [ApiController]
    public class BacklogYearlyFarmerRegistrationController(BacklogYearlyFarmerRegistrationRepository repository) : ControllerBase
    {
        [HttpGet("distwise-farmer-registration")]
        [EndpointSummary("Get backlog report of district-wise farmer registration")]
        [EndpointDescription("Retrieves the backlog report of district-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetBacklogRptOfDistWiseFarmerRegistrationAsync([FromQuery] int financialYear)
        {

            var result = await repository.GetBacklogRptOfDistWiseFarmerRegistrationAsync(financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("blockwise-farmer-registration")]
        [EndpointSummary("Get backlog report of block-wise farmer registration")]
        [EndpointDescription("Retrieves the backlog report of block-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetBacklogRptOfBlockWiseFarmerRegistrationAsync([FromQuery] int districtCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetBacklogRptOfBlockWiseFarmerRegistrationAsync(districtCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("rheowise-farmer-registration")]
        [EndpointSummary("Get backlog yearly report of rheo-wise farmer registration")]
        [EndpointDescription("Retrieves backlog the yearly report of rheo-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetBacklogRptOfRheoWiseFarmerRegistrationAsync([FromQuery] int departmentCode, [FromQuery] int districtCode, [FromQuery] int subDistrictCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetBacklogRptOfRheoWiseFarmerRegistrationAsync(new RheoWiseFarmerFilterDto
            {
                DepartmentCode = departmentCode,
                DistrictCode = districtCode,
                SubDistrictCode = subDistrictCode,
                FinancialYear = financialYear
            });
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("villagewise-farmer-registration")]
        [EndpointSummary("Get backlog yearly report of village-wise farmer registration")]
        [EndpointDescription("Retrieves the backlog yearly report of village-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetBacklogRptOfVillageWiseFarmerRegistrationAsync([FromQuery] int officerCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetBacklogRptOfVillageWiseFarmerRegistrationAsync(officerCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("farmerwise-farmer-registration")]
        [EndpointSummary("Get yearly backlog report of farmer-wise farmer registration")]
        [EndpointDescription("Retrieves the backlog yearly report of farmer-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetBacklogRptOfFarmerWiseFarmerRegistrationAsync(
           [FromQuery] int departmentCode,
           [FromQuery] int districtCode,
           [FromQuery] int subDistrictCode,
           [FromQuery] int villageCode,
           [FromQuery] int officerCode,
           [FromQuery] int financialYear,
           [FromQuery] int schemeTypeId,
           [FromQuery] int schemeId,
           [FromQuery] int componentId
       )
        {

            var result = await repository.GetBacklogRptOfFarmerWiseFarmerRegistrationAsync(new FarmerWiseReportFilterDto
            {
                DepartmentCode = departmentCode,
                DistrictCode = districtCode,
                SubDistrictCode = subDistrictCode,
                VillageCode = villageCode,
                OfficerCode = officerCode,
                FinancialYear = financialYear,
                SchemeType = schemeTypeId,
                SchemeId = schemeId,
                ComponentId = componentId
            });
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }
    }
}
