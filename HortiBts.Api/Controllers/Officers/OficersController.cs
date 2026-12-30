using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.Officers;
using HortiBts.Shared.Dtos.Officers;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Officers
{
    [Route("api/officers")]
    [ApiController]
    public class OfficersController(OfficersRepository officersRepository, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        [HttpGet("all-dept-officers")]
        [EndpointSummary("Get all department officers from state")]
        [EndpointDescription("Retrieves the list of all department officers of the state available in the system.")]
        public async Task<IActionResult> GetAllDepartmentOfficersList([FromQuery] int departmentCode)
        {

            var result = await officersRepository.GetDepartmentOfficersListByAsync(departmentCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("all-rheo-officers")]
        [EndpointSummary("Get all rheo officers from state")]
        [EndpointDescription("Retrieves the list of all rheo officers of the state available in the system.")]
        public async Task<IActionResult> GetAllRheoOfficersList([FromQuery] int departmentCode)
        {

            var result = await officersRepository.GetAllOfficersListByAsync(departmentCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("rheo-officers-from-district")]
        [EndpointSummary("Get all rheo officers from district")]
        [EndpointDescription("Retrieves the list of all rheo officers of the district available in the system.")]
        public async Task<IActionResult> GetRheoOfficersListFromDistrictCode([FromQuery] int departmentCode, [FromQuery] int districtCode)
        {
            var result = await officersRepository.GetOfficersListByDistrictCodeAsync(departmentCode, districtCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("rheo-officers-from-sub-district")]
        [EndpointSummary("Get all rheo officers from sub-district")]
        [EndpointDescription("Retrieves the list of all rheo officers of the sub-district of the district available in the system.")]
        public async Task<IActionResult> GetRheoOfficersListFromSubDistrictCode([FromQuery] int departmentCode, [FromQuery] int subDistrictCode)
        {

            var result = await officersRepository.GetOfficersListBySubDistrictCodeAsync(departmentCode, subDistrictCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("rheo-officers-from-village")]
        [EndpointSummary("Get all rheo officers from village")]
        [EndpointDescription("Retrieves the list of all rheo officers of the village of the sub-district available in the system.")]
        public async Task<IActionResult> GetRheoOfficersListFromVillageCode([FromQuery] int departmentCode, [FromQuery] int villageCode)
        {

            var result = await officersRepository.GetOfficersListByVillageCodeAsync(departmentCode, villageCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("rheo-officer-mapped-villages")]
        [EndpointSummary("Get all mapped villages of rheo officer")]
        [EndpointDescription("Retrieves the list of all mapped villages of rheo officer available in the system.")]
        public async Task<IActionResult> GetRheoOfficerMappedVillages([FromQuery] int departmentCode, [FromQuery] int officerCode)
        {
            var result = await officersRepository.GetRheoOfficerMappedVillagesListAsync(departmentCode, officerCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("rheo-officer-previously-available-villages")]
        [EndpointSummary("Get all previously available villages of rheo officer")]
        [EndpointDescription("Retrieves the list of all  previously available villages of rheo officer available in the system.")]
        public async Task<IActionResult> GetRheoOfficerPreviousAvailableVillages([FromQuery] int officerCode, [FromQuery] int flag)
        {

            var result = await officersRepository.GetRheoOfficerPreviousAvailableVillagesListAsync(officerCode, flag);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("rheo-officer-list-for-charge-transfer")]
        [EndpointSummary("Get all rheo officer available for charge transfer")]
        [EndpointDescription("Retrieves the list of all rheo officer available for charge transfer in the system.")]
        public async Task<IActionResult> GetRheoOfficersListForChargeTranser([FromQuery] int departmentCode, [FromQuery] int districtCode)
        {
            var result = await officersRepository.GetRheoOfficersListForChargeTranserAsync(departmentCode, districtCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPost("save-officer")]
        [EndpointSummary("Add a new RHEO officer")]
        [EndpointDescription("Inserts the officer and maps the selected villages in one transaction.")]
        public async Task<IActionResult> SaveOfficer([FromBody] SaveOfficerDto dto)
        {

            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);
            var createdBy = User.Identity?.Name ?? "0";

            var result = await officersRepository.SaveOfficerAsync(dto, createdBy, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);   // Result<int> = new officer_code

        }

        [HttpPost("transfer-charge")]
        [EndpointSummary("Transfer villages from one officer to another")]
        [EndpointDescription("Writes village history, moves the mapping and assigns vacant villages in one transaction.")]
        public async Task<IActionResult> TransferCharge([FromBody] SaveOfficerChargeTransferDto dto)
        {
            var hasSource = dto.SourceVillageCodes.Count > 0;

            if (dto.TargetOfficerCode <= 0 || dto.TargetRole <= 0
                || (hasSource && (dto.SourceOfficerCode <= 0 || dto.SourceRole <= 0
                                  || dto.SourceOfficerCode == dto.TargetOfficerCode))
                || (!hasSource && dto.VacantVillageCodes.Count == 0))
            {
                return Problem(detail: "Invalid data.", statusCode: 400);
            }

            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            // Same convention as your other pages: Name holds the numeric UserId
            // (for a District user that is the district code, for Admin it is 100).
            var userId = int.TryParse(User.Identity?.Name, out var uid) ? uid : 0;
            var isAdmin = User.IsInRole("Admin");

            var result = await officersRepository.TransferChargeAsync(dto, userId, isAdmin, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
