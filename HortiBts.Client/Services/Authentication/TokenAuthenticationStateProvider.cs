using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace HortiBts.Client.Services.Authentication
{
    public class TokenAuthenticationStateProvider(IJSRuntime js) : AuthenticationStateProvider
    {
        private const string AccessTokenKey = "Hortibts_token";
        private const string RefreshTokenKey = "Hortibts_refresh_token";

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await js.InvokeAsync<string?>("localStorage.getItem", AccessTokenKey);

                var identity = new ClaimsIdentity();

                if (!string.IsNullOrWhiteSpace(token) && !IsExpired(token))
                {
                    identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
                }
                else if (!string.IsNullOrWhiteSpace(token))
                {
                    await js.InvokeVoidAsync("localStorage.removeItem", AccessTokenKey);
                }

                return new AuthenticationState(new ClaimsPrincipal(identity));
            }
            catch (Exception ex) when (ex is JSException or InvalidOperationException)
            {
                // JS interop unavailable or failed.
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }
        }

        public async Task MarkUserAsAuthenticated(string accessToken, string refreshToken)
        {
            await SaveTokensAndNotifyAsync(accessToken, refreshToken);
        }

        public async Task UpdateTokensAsync(string accessToken, string refreshToken)
        {
            await SaveTokensAndNotifyAsync(accessToken, refreshToken);
        }

        private async Task SaveTokensAndNotifyAsync(string accessToken, string refreshToken)
        {
            await SetLocalStorageAsync(AccessTokenKey, accessToken);
            await SetLocalStorageAsync(RefreshTokenKey, refreshToken);

            var identity = new ClaimsIdentity(ParseClaimsFromJwt(accessToken), "jwt");

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
        }

        public async Task MarkUserAsLoggedOut()
        {
            await RemoveLocalStorageAsync(AccessTokenKey);
            await RemoveLocalStorageAsync(RefreshTokenKey);

            var identity = new ClaimsIdentity();

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
        }

        public async Task<string?> GetTokenAsync()
        {
            var token = await GetLocalStorageAsync(AccessTokenKey);

            return string.IsNullOrWhiteSpace(token) || IsExpired(token) ? null : token;
        }

        public async Task<string?> GetRefreshTokenAsync()
        {
            var token = await GetLocalStorageAsync(RefreshTokenKey);

            return string.IsNullOrWhiteSpace(token)
                ? null
                : token;
        }

        private static bool IsExpired(string jwt)
        {
            var claims = ParseClaimsFromJwt(jwt);
            var exp = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
            if (exp is null) return true;
            var expDate = DateTimeOffset.FromUnixTimeSeconds(long.Parse(exp));
            return expDate < DateTimeOffset.UtcNow;
        }

        private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var payload = jwt.Split('.')[1];
            var json = Encoding.UTF8.GetString(ParseBase64WithoutPadding(payload));
            var kvp = JsonSerializer.Deserialize<Dictionary<string, object>>(json)!;

            return kvp.Select(kv => new Claim(
                kv.Key switch
                {
                    "role" or "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role" => ClaimTypes.Role,
                    "unique_name" or "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name" => ClaimTypes.Name,
                    _ => kv.Key
                },
                kv.Value.ToString() ?? ""));
        }

        private static byte[] ParseBase64WithoutPadding(string base64)
        {
            base64 = base64.Replace('-', '+').Replace('_', '/');
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }

        private async Task SetLocalStorageAsync(string key, string value)
        {
            try
            {
                await js.InvokeVoidAsync("localStorage.setItem", key, value);
            }
            catch (Exception ex) when (
                ex is JSException or InvalidOperationException)
            {
                throw new InvalidOperationException(
                    $"Unable to save authentication data: {key}", ex);
            }
        }

        private async Task RemoveLocalStorageAsync(string key)
        {
            try
            {
                await js.InvokeVoidAsync("localStorage.removeItem", key);
            }
            catch (Exception ex) when (
                ex is JSException or InvalidOperationException)
            {
                throw new InvalidOperationException(
                    $"Unable to remove authentication data: {key}", ex);
            }
        }

        private async Task<string?> GetLocalStorageAsync(string key)
        {
            try
            {
                return await js.InvokeAsync<string?>(
                    "localStorage.getItem", key);
            }
            catch (Exception ex) when (
                ex is JSException or InvalidOperationException)
            {
                return null;
            }
        }
    }
}