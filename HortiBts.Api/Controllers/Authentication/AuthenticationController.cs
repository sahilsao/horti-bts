using HortiBts.Api.Repositories.Authentication;
using HortiBts.Shared.Dtos.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Authentication;

[ApiController]
[Route("api/authentication")]
public class AuthenticationController(IAuthenticationRepository AuthenticationRepository, ILogger<AuthenticationController> logger) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EndpointSummary("User login")]
    [EndpointDescription("Authenticates a user using their login type, user ID, and password, and returns authentication tokens on successful login.")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            var result = await AuthenticationRepository.LoginAsync(
                request.LoginType,
                request.UserId,
                request.Password);

            return result.IsSuccess
                ? Ok(result.Data)
                : Unauthorized(result.Error);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during login for user {UserId}.", request.UserId);
            return Problem(detail: "An unexpected error occurred. Please try again later.", statusCode: 500);
        }
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EndpointSummary("Refresh access token")]
    [EndpointDescription("Generates a new access token using a valid refresh token.")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
    {
        try
        {
            var result = await AuthenticationRepository.RefreshTokenAsync(dto.RefreshToken);

            return result.IsSuccess
                ? Ok(result.Data)
                : Unauthorized(result.Error);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while refreshing the token.");
            return Problem(detail: "An unexpected error occurred. Please try again later.", statusCode: 500);
        }
    }

    [HttpPost("logout")]
    [Authorize]
    [EndpointSummary("User logout")]
    [EndpointDescription("Logs out the currently authenticated user and invalidates the supplied refresh token.")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto? dto)
    {
        try
        {
            await AuthenticationRepository.LogoutAsync(dto?.RefreshToken);

            return Ok();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during logout.");
            return Problem(detail: "An unexpected error occurred. Please try again later.", statusCode: 500);
        }
    }

    [HttpPost("admin-change-password")]
    [Authorize(Roles = "Admin")]
    [EndpointSummary("Change Admin password")]
    [EndpointDescription("Allows the currently authenticated user to change their password by providing the current password and a new password.")]
    public async Task<IActionResult> ChangeAdminPassword([FromBody] ChangePasswordDto request)
    {
        try
        {
            var result = await AuthenticationRepository.ChangeAdminPasswordAsync(
                request.CurrentPassword,
                request.NewPassword);

            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Error, statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while changing the password.");
            return Problem(detail: "An unexpected error occurred. Please try again later.", statusCode: 500);
        }
    }

    [HttpPost("district-change-password")]
    [Authorize(Roles = "District")]
    [EndpointSummary("Change District password")]
    [EndpointDescription("Allows the currently authenticated user to change their password by providing the current password and a new password.")]
    public async Task<IActionResult> ChangeDistrictPassword([FromBody] ChangePasswordDto request)
    {
        try
        {
            var result = await AuthenticationRepository.ChangeDistrictPasswordAsync(
                request.CurrentPassword,
                request.NewPassword);

            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Error, statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while changing the password.");
            return Problem(detail: "An unexpected error occurred. Please try again later.", statusCode: 500);
        }
    }

    [HttpPost("rheo-change-password")]
    [Authorize(Roles = "RHEO")]
    [EndpointSummary("Change RHEO password")]
    [EndpointDescription("Allows the currently authenticated user to change their password by providing the current password and a new password.")]
    public async Task<IActionResult> ChangeRHEOPassword([FromBody] ChangePasswordDto request)
    {
        try
        {
            var result = await AuthenticationRepository.ChangeRHEOPasswordAsync(
                request.CurrentPassword,
                request.NewPassword);

            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Error, statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while changing the password.");
            return Problem(detail: "An unexpected error occurred. Please try again later.", statusCode: 500);
        }
    }

    [HttpPost("admin-reset-password")]
    [Authorize(Roles = "Admin")]
    [EndpointSummary("Reset user password")]
    [EndpointDescription("Allows an administrator to reset the password of a specified user.")]
    public async Task<IActionResult> ResetAdminPassword([FromBody] AdminResetPasswordDto request)
    {
        try
        {
            var result = await AuthenticationRepository.ResetAdminPasswordAsync(
                request.UserId,
                request.NewPassword);

            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Error, statusCode: 500);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while resetting the password for user {UserId}.", request.UserId);
            return Problem(detail: "An unexpected error occurred. Please try again later.", statusCode: 500);
        }
    }
}