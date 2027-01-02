using HortiBts.Api.Helpers;
using HortiBts.Api.Repositories.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Users
{
    [Route("api/users")]
    [ApiController]
    public class UsersController(UsersRepository repository, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        [HttpGet("district/login-users")]
        [EndpointSummary("Get all districts users")]
        [EndpointDescription("Retrieves the list of all districts login users.")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDistrictsUsers(int departmentCode, int userType)
        {

            var result = await repository.GetDistrictsUsersAsync(departmentCode, userType);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPost("district/reset-password")]
        [EndpointSummary("Reset password for districts users")]
        [EndpointDescription("Resets the password for districts login users.")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DistrictResetPassword([FromQuery] int districtCode, [FromQuery] int departmentCode, [FromQuery] int userType)
        {

            var defaultHash = "$2y$10$bxLphQHZp96xv8mFT6iicutES5GmXmQh2W.SsDWiydIxtv7qNOjd.";
            var PasswordFlag = 0;

            if (string.IsNullOrWhiteSpace(defaultHash))
                return StatusCode(500, "Reset password is not configured.");

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.DistrictResetPasswordAsync(
                districtCode, departmentCode, userType,
                defaultHash, PasswordFlag, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPost("shdo/reset-password")]
        [Authorize(Roles = "Admin")]
        [EndpointSummary("Reset password for shdo users")]
        [EndpointDescription("Resets the password for shdo login users.")]
        public async Task<IActionResult> ShdoResetPassword([FromQuery] int officerCode, [FromQuery] int userType)
        {

            var defaultHash = "$2y$10$bxLphQHZp96xv8mFT6iicutES5GmXmQh2W.SsDWiydIxtv7qNOjd.";
            var PasswordFlag = 0;

            if (string.IsNullOrWhiteSpace(defaultHash))
                return StatusCode(500, "Reset password is not configured.");

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.ShdoResetPasswordAsync(
                officerCode, userType,
                defaultHash, PasswordFlag, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpPost("rheo/reset-password")]
        [Authorize(Roles = "Admin")]
        [EndpointSummary("Reset password for rheo users")]
        [EndpointDescription("Resets the password for rheo login users.")]
        public async Task<IActionResult> RheoResetPassword([FromQuery] int officerCode, [FromQuery] int userType)
        {

            var defaultHash = "$2y$10$bxLphQHZp96xv8mFT6iicutES5GmXmQh2W.SsDWiydIxtv7qNOjd.";
            var PasswordFlag = 0;

            if (string.IsNullOrWhiteSpace(defaultHash))
                return StatusCode(500, "Reset password is not configured.");

            var userId = User.Identity?.Name ?? "0";
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            var result = await repository.RheoResetPasswordAsync(
                officerCode, userType,
                defaultHash, PasswordFlag, clientIp);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
