using HortiBts.Api.Repositories.Reports.PreviousFY.Applications;
using HortiBts.Shared.Dtos.Reports.PreviousFY.Applications;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Reports.PreviousFY.Applications
{
    [Route("api/reports/applications/previous")]
    [ApiController]
    public class FarmerApplicationsController(FarmerApplicationsRepository repository) : ControllerBase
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

        [HttpGet("approved-farmers-list")]
        [EndpointSummary("Get approved farmers applications list report")]
        [EndpointDescription("Retrieves the approved farmers list of farmer applications. Optionally filters by district/subdistrict/officercode/schemetype/schemeid/statuscode/fy code.")]
        public async Task<IActionResult> GetApplicationsListRptOfApprovedFarmersAsync([FromQuery] int districtCode, [FromQuery] int subDistrictCode, [FromQuery] int villageCode, [FromQuery] int officerCode, [FromQuery] int schemeTypeId, [FromQuery] int schemeId, [FromQuery] char statusCode, [FromQuery] int financialYear)
        {

            var result = await repository.GetRptOfApprovedFarmersApplicationsAsync(districtCode, subDistrictCode, villageCode, officerCode, schemeTypeId, schemeId, statusCode, financialYear);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result);

        }
    }
}
