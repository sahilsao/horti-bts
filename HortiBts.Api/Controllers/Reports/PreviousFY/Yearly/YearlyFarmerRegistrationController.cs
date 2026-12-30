using HortiBts.Api.Repositories.Reports.PreviousFY.Yearly;
using HortiBts.Shared.Dtos.Reports.PreviousFY.Yearly;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Reports.PreviousFY.Yearly
{
    [Route("api/reports/yearly/previous")]
    [ApiController]
    public class YearlyFarmerRegistrationController(YearlyFarmerRegistrationRepository repository) : ControllerBase
    {
        [HttpGet("distwise-farmer-registration")]
        [EndpointSummary("Get yearly report of district-wise farmer registration")]
        [EndpointDescription("Retrieves the yearly report of district-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetYearlyRptOfDistWiseFarmerRegistrationAsync([FromQuery] int financialYear)
        {

            var result = await repository.GetYearlyRptOfDistWiseFarmerRegistrationAsync(financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("blockwise-farmer-registration")]
        [EndpointSummary("Get yearly report of block-wise farmer registration")]
        [EndpointDescription("Retrieves the yearly report of block-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetYearlyRptOfBlockWiseFarmerRegistrationAsync([FromQuery] int districtCode, [FromQuery] int financialYear)
        {
            var result = await repository.GetYearlyRptOfBlockWiseFarmerRegistrationAsync(districtCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("rheowise-farmer-registration")]
        [EndpointSummary("Get yearly report of rheo-wise farmer registration")]
        [EndpointDescription("Retrieves the yearly report of rheo-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetYearlyRptOfRheoWiseFarmerRegistrationAsync([FromQuery] int departmentCode, [FromQuery] int districtCode, [FromQuery] int subDistrictCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetYearlyRptOfRheoWiseFarmerRegistrationAsync(new RheoWiseFarmerFilterDto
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
        [EndpointSummary("Get yearly report of village-wise farmer registration")]
        [EndpointDescription("Retrieves the yearly report of village-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetYearlyRptOfVillageWiseFarmerRegistrationAsync([FromQuery] int officerCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetYearlyRptOfVillageWiseFarmerRegistrationAsync(officerCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("farmerwise-farmer-registration")]
        [EndpointSummary("Get yearly report of farmer-wise farmer registration")]
        [EndpointDescription("Retrieves the yearly report of farmer-wise farmer registration for a specified financial year.")]
        public async Task<IActionResult> GetYearlyRptOfFarmerWiseFarmerRegistrationAsync(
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

            var result = await repository.GetYearlyRptOfFarmerWiseFarmerRegistrationAsync(new FarmerWiseReportFilterDto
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
