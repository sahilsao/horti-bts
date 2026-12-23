using Dapper;
using HortiBts.Api.Data;
using HortiBts.Api.Helpers;
using HortiBts.Shared.Enums.Authentication;

namespace HortiBts.Api.Repositories.Authentication
{
    internal interface IPasswordRepository
    {
        Task<PasswordUpdateResult> UpdateAdminPasswordAsync(string userId, string currentPassword, string newPassword);
        Task<PasswordUpdateResult> UpdateDistrictPasswordAsync(string userId, string currentPassword, string newPassword);
        Task<PasswordUpdateResult> UpdateRHEOPasswordAsync(string userId, string currentPassword, string newPassword);
        Task<PasswordUpdateResult> ResetAdminPasswordAsync(string userId, string newPassword);
    }

    public class PasswordRepository(IDbConnectionFactory dbFactory, IHttpContextAccessor httpContextAccessor) : IPasswordRepository
    {
        public async Task<PasswordUpdateResult> UpdateAdminPasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            const string fetchSql = "SELECT password FROM tbl_login WHERE district_code = @UserId AND department_code = 3 AND usertype = 13";
            const string updateSql = "UPDATE tbl_login SET password = @NewPassword, password_flag = 1, ipaddress = @ClientIp, updated_at = CURRENT_TIMESTAMP WHERE district_code = @UserId AND department_code = 3 AND usertype = 13";

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            var storedHash = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { UserId = userId, ClientIp = clientIp });
            if (storedHash is null) return PasswordUpdateResult.UserNotFound;

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, storedHash))
                return PasswordUpdateResult.WrongCurrentPassword;

            var newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await connection.ExecuteAsync(updateSql, new { NewPassword = newHash, UserId = userId, ClientIp = clientIp });
            return PasswordUpdateResult.Success;
        }

        public async Task<PasswordUpdateResult> UpdateDistrictPasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            const string fetchSql = "SELECT password FROM tbl_login WHERE district_code = @UserId AND department_code = 3";
            const string updateSql = "UPDATE tbl_login SET password = @NewPassword, password_flag = 1, ipaddress = @ClientIp, updated_at = CURRENT_TIMESTAMP WHERE district_code = @UserId AND department_code = 3";

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            var storedHash = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { UserId = userId, ClientIp = clientIp });
            if (storedHash is null) return PasswordUpdateResult.UserNotFound;

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, storedHash))
                return PasswordUpdateResult.WrongCurrentPassword;

            var newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await connection.ExecuteAsync(updateSql, new { NewPassword = newHash, UserId = userId, ClientIp = clientIp });
            return PasswordUpdateResult.Success;
        }

        public async Task<PasswordUpdateResult> UpdateRHEOPasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var clientIp = IpAddressHelper.GetClientIp(httpContextAccessor);

            const string fetchSql = "SELECT password FROM mas_raeo WHERE officer_code = @UserId AND usertype = 3";
            const string updateSql = "UPDATE mas_raeo SET password = @NewPassword, password_flag = 1, ip_address = @ClientIp, updated_at = CURRENT_TIMESTAMP WHERE officer_code = @UserId AND usertype = 3";

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            var storedHash = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { UserId = userId, ClientIp = clientIp });
            if (storedHash is null) return PasswordUpdateResult.UserNotFound;

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, storedHash))
                return PasswordUpdateResult.WrongCurrentPassword;

            var newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await connection.ExecuteAsync(updateSql, new { NewPassword = newHash, UserId = userId, ClientIp = clientIp });
            return PasswordUpdateResult.Success;
        }

        public async Task<PasswordUpdateResult> ResetAdminPasswordAsync(string userId, string newPassword)
        {
            const string fetchSql = "SELECT password FROM tbl_login WHERE district_code = @UserId AND department_code = 3 AND usertype = 13";
            const string updateSql = "UPDATE tbl_login SET password = @NewPassword, password_flag = 1, ipaddress = @ClientIp, updated_at = CURRENT_TIMESTAMP WHERE district_code = @UserId AND department_code = 3 AND usertype = 13";

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            var exists = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { UserId = userId });
            if (exists is null) return PasswordUpdateResult.UserNotFound;

            var newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await connection.ExecuteAsync(updateSql, new { NewPassword = newHash, UserId = userId });
            return PasswordUpdateResult.Success;
        }
    }
}

