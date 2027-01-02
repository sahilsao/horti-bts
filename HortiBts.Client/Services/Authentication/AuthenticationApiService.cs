using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Authentication;
using HortiBts.Shared.Enums.Authentication;
using Microsoft.AspNetCore.Components.Authorization;

namespace HortiBts.Client.Services.Authentication
{
    public class AuthenticationApiService(HttpClient http, AuthenticationStateProvider authStateProvider)
    {
        private readonly TokenAuthenticationStateProvider _authStateProvider = (TokenAuthenticationStateProvider)authStateProvider;

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginType loginType, string userId, string password, string captchaId, string captchaInput, bool forceLogin = false)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/authentication/login", new LoginRequestDto
                {
                    LoginType = loginType,
                    UserId = userId,
                    Password = password,
                    CaptchaId = captchaId,
                    CaptchaInput = captchaInput,
                    ForceLogin = forceLogin
                });
                if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    return Result<LoginResponseDto>.Failure("ALREADY_LOGGED_IN");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Result<LoginResponseDto>.Failure(string.IsNullOrWhiteSpace(error) ? "Invalid User ID or Password." : error);
                }

                var data = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                if (data is null) return Result<LoginResponseDto>.Failure("Empty response from server.");

                await _authStateProvider.MarkUserAsAuthenticated(data.AccessToken, data.RefreshToken);
                return Result<LoginResponseDto>.Success(data);
            }
            catch (Exception ex)
            {
                return Result<LoginResponseDto>.Failure($"Login failed: {ex.Message}");
            }
        }

        public async Task<Result<LoginResponseDto>> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/authentication/refresh", new RefreshTokenRequestDto
                {
                    RefreshToken = refreshToken
                });

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Result<LoginResponseDto>.Failure(string.IsNullOrWhiteSpace(error) ? "Session expired." : error);
                }

                var data = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                if (data is null) return Result<LoginResponseDto>.Failure("Empty response from server.");

                await _authStateProvider.UpdateTokensAsync(data.AccessToken, data.RefreshToken);
                return Result<LoginResponseDto>.Success(data);
            }
            catch (Exception ex)
            {
                return Result<LoginResponseDto>.Failure($"Refresh failed: {ex.Message}");
            }
        }

        public async Task<Result<PasswordUpdateResult>> ChangeAdminPasswordAsync(string currentPassword, string newPassword)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/authentication/admin-change-password", new ChangePasswordDto(currentPassword, newPassword));
                if (!response.IsSuccessStatusCode)
                    return Result<PasswordUpdateResult>.Failure(await response.Content.ReadAsStringAsync());

                var result = await response.Content.ReadFromJsonAsync<PasswordUpdateResult>();
                return Result<PasswordUpdateResult>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PasswordUpdateResult>.Failure($"Failed to update password: {ex.Message}");
            }
        }

        public async Task<Result<PasswordUpdateResult>> ChangeDistrictPasswordAsync(string currentPassword, string newPassword)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/authentication/district-change-password", new ChangePasswordDto(currentPassword, newPassword));
                if (!response.IsSuccessStatusCode)
                    return Result<PasswordUpdateResult>.Failure(await response.Content.ReadAsStringAsync());

                var result = await response.Content.ReadFromJsonAsync<PasswordUpdateResult>();
                return Result<PasswordUpdateResult>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PasswordUpdateResult>.Failure($"Failed to update password: {ex.Message}");
            }
        }

        public async Task<Result<PasswordUpdateResult>> ChangeRHEOPasswordAsync(string currentPassword, string newPassword)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/authentication/rheo-change-password", new ChangePasswordDto(currentPassword, newPassword));
                if (!response.IsSuccessStatusCode)
                    return Result<PasswordUpdateResult>.Failure(await response.Content.ReadAsStringAsync());

                var result = await response.Content.ReadFromJsonAsync<PasswordUpdateResult>();
                return Result<PasswordUpdateResult>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PasswordUpdateResult>.Failure($"Failed to update password: {ex.Message}");
            }
        }

        public async Task<Result<PasswordUpdateResult>> ResetAdminPasswordAsync(string userId, string newPassword)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/authentication/admin-reset-password", new AdminResetPasswordDto(userId, newPassword));
                if (!response.IsSuccessStatusCode)
                    return Result<PasswordUpdateResult>.Failure(await response.Content.ReadAsStringAsync());

                var result = await response.Content.ReadFromJsonAsync<PasswordUpdateResult>();
                return Result<PasswordUpdateResult>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PasswordUpdateResult>.Failure($"Failed to reset password: {ex.Message}");
            }
        }

        public async Task LogoutAsync(string? refreshToken = null)
        {
            var token = refreshToken ?? await _authStateProvider.GetRefreshTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
            {
                try
                {
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                    await http.PostAsJsonAsync(
                        "api/authentication/logout",
                        new RefreshTokenRequestDto { RefreshToken = token },
                        cts.Token);
                }
                catch { /* revoke is best effort; local logout continues */ }
            }

            await _authStateProvider.MarkUserAsLoggedOut();
        }
    }
}