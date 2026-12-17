
using HortiBts.Client.MultiLanguage;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace HortiBts.Client.Services.Authentication
{
    public interface IUserContextService
    {
        Task<CurrentUserInfo> GetCurrentUserAsync();
        string GetUserRoleText(CurrentUserInfo currentUser);
        string GetUserNameText(CurrentUserInfo currentUser);
        string GetRheoUserDistrictCode(CurrentUserInfo currentUser);
        string GetRheoUserSubDistrictCode(CurrentUserInfo currentUser);
    }

    public record CurrentUserInfo(
        string UserId,
        string UsernameEn,
        string UsernameHi,
        int UserType,
        string DistrictCode = "",
        string SubDistrictCode = "");

    public class UserContextService : IUserContextService, IDisposable
    {
        private readonly AuthenticationStateProvider authStateProvider;
        private readonly LanguageService lang;
        private Task<AuthenticationState> authenticationStateTask;

        public UserContextService(AuthenticationStateProvider authStateProvider, LanguageService lang)
        {
            this.authStateProvider = authStateProvider;
            this.lang = lang;

            authenticationStateTask = authStateProvider.GetAuthenticationStateAsync();

            authStateProvider.AuthenticationStateChanged += OnAuthenticationStateChanged;
        }
        private void OnAuthenticationStateChanged(Task<AuthenticationState> task)
        {
            authenticationStateTask = task;
        }

        public async Task<CurrentUserInfo> GetCurrentUserAsync()
        {
            var authState = await authenticationStateTask;
            var user = authState.User;

            var userId = user.Identity?.Name ?? "";
            var usernameEn = user.FindFirst("username_en")?.Value ?? "";
            var usernameHi = user.FindFirst("username_hi")?.Value ?? "";
            var districtCode = user.FindFirst("district_code")?.Value ?? "";
            var subDistrictCode = user.FindFirst("subdistrict_code")?.Value ?? "";

            var userTypeClaim =
                user.FindFirst("UserType")?.Value ??
                user.FindFirst(ClaimTypes.Role)?.Value ??
                "0";

            int.TryParse(userTypeClaim, out var userType);

            return new CurrentUserInfo(
                userId,
                usernameEn,
                usernameHi,
                userType,
                districtCode,
                subDistrictCode);
        }

        public string GetUserRoleText(CurrentUserInfo currentUser)
        {
            return currentUser.UserType switch
            {
                13 => lang.Text("Director", "संचालक"),
                14 => lang.Text("DDH", "उप संचालक उद्यान"),
                15 => lang.Text(
                    $"SHDO - {currentUser.UserId}",
                    $"एसएचडीओ - {currentUser.UserId}"),
                12 => lang.Text(
                    $"RHEO - {currentUser.UserId}",
                    $"आरएचईओ - {currentUser.UserId}"),
                _ => string.Empty
            };
        }

        public string GetUserNameText(CurrentUserInfo currentUser)
        {
            return lang.Text(
                currentUser.UsernameEn,
                currentUser.UsernameHi);
        }

        public string GetRheoUserDistrictCode(CurrentUserInfo currentUser)
            => currentUser.DistrictCode;

        public string GetRheoUserSubDistrictCode(CurrentUserInfo currentUser)
            => currentUser.SubDistrictCode;

        public void Dispose()
        {
            authStateProvider.AuthenticationStateChanged -=
                OnAuthenticationStateChanged;
        }
    }
}
