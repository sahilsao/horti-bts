using HortiBts.Api.Repositories.Reports.CurrentFY.Applications;
using HortiBts.Shared.Dtos.Reports.CurrentFY.Applications;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Reports.CurrentFY.Applications
{
    [Route("api/reports/applications/current")]
    [ApiController]
    public class NewFarmerApplicationsController(NewFarmerApplicationsRepository repository) : ControllerBase
    {

        [HttpGet("districtwise-list")]
        [EndpointSummary("Get district-wise applications list report")]
        [EndpointDescription("Retrieves the district-wise applications list of farmer applications. filters by fy code.")]
        public async Task<IActionResult> GetApplicationsListRptOfDistrictWiseAsync([FromQuery] int financialYear)
        {

            var result = await repository.GetRptOfDistrictWiseApplicationsAsync(financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("blockwise-list")]
        [EndpointSummary("Get block-wise applications list report")]
        [EndpointDescription("Retrieves the block-wise applications list of farmer applications. filters by districtcode, fy code.")]
        public async Task<IActionResult> GetApplicationsListRptOfBlockWiseAsync([FromQuery] int districtCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetRptOfBlockWiseApplicationsAsync(districtCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("rheowise-list")]
        [EndpointSummary("Get RHEO-wise applications list report")]
        [EndpointDescription("Retrieves the RHEO-wise applications list of farmer applications. filters by districtcode, subdistrictcode, fy code.")]
        public async Task<IActionResult> GetApplicationsListRptOfRheoWiseAsync([FromQuery] int departmentCode, [FromQuery] int districtCode, [FromQuery] int subDistrictCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetRptOfRheoWiseApplicationsAsync(departmentCode, districtCode, subDistrictCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("villagewise-list")]
        [EndpointSummary("Get village-wise applications list report")]
        [EndpointDescription("Retrieves the village-wise applications list of farmer applications. filters by oficercode & fy code.")]
        public async Task<IActionResult> GetApplicationsListRptOfVillageWiseAsync([FromQuery] int officerCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetRptOfVillageWiseApplicationsAsync(officerCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }

        [HttpGet("farmerwise-list")]
        [EndpointSummary("Get farmer-wise applications list report")]
        [EndpointDescription("Retrieves the farmer-wise applications list of farmer applications. Optionally filters by district/subdistrict,officercode/fy code.")]
        public async Task<IActionResult> GetApplicationsListRptOfFarmerWiseAsync([FromQuery] int districtCode, [FromQuery] int subDistrictCode, [FromQuery] int villageCode, [FromQuery] int officerCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetRptOfFarmerWiseApplicationsAsync(districtCode, subDistrictCode, villageCode, officerCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }
    }
}
