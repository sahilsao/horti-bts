using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Users;

namespace HortiBts.Api.Repositories.Users
{
    public interface IUsersRepository
    {
        Task<Result<List<DistrictUsersDto>>> GetDistrictsUsersAsync(int departmentCode, int userType);


        // district users password reset
        Task<Result<bool>> DistrictResetPasswordAsync(
            int districtCode, int departmentCode, int userType,
            string passwordHash, int passwordFlag, string? ipAddress);

        // shdo user password reset

        Task<Result<bool>> ShdoResetPasswordAsync(
        int officerCode, int userType,
        string passwordHash, int passwordFlag, string? ipAddress);

        // rheo user password reset

        Task<Result<bool>> RheoResetPasswordAsync(
        int officerCode, int userType,
        string passwordHash, int passwordFlag, string? ipAddress);
    }

    public class UsersRepository(IDbConnectionFactory dbFactory) : IUsersRepository
    {
        public async Task<Result<List<DistrictUsersDto>>> GetDistrictsUsersAsync(int departmentCode, int userType)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                SELECT
                    tl.district_code,
                    tl.district_name,
                    rd.DistrictNameHindi,
                    tl.department_code,
                    tl.department_name_eng,
                    tl.department_name,
                    tl.usertype
                FROM
                    tbl_login tl
                INNER JOIN rev_district rd ON tl.district_code = rd.DistrictCensus	
                WHERE
                    tl.department_code = @DepartmentCode
                    AND tl.usertype = @UserType
                ORDER BY
                    tl.district_name
                """;
                var result = await connection.QueryAsync<DistrictUsersDto>(sql, new { DepartmentCode = departmentCode, UserType = userType });
                return Result<List<DistrictUsersDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<DistrictUsersDto>>.Failure($"Failed to fetch districts users: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DistrictResetPasswordAsync(
        int districtCode, int departmentCode, int userType,
        string passwordHash, int passwordFlag, string? ipAddress)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                UPDATE tbl_login
                SET PASSWORD      = @PasswordHash,
                    password_flag = @PasswordFlag,
                    ipaddress     = @IpAddress
                WHERE district_code   = @DistrictCode
                AND department_code = @DepartmentCode
                AND usertype        = @UserType
                """;

                var rows = await connection.ExecuteAsync(sql, new
                {
                    PasswordHash = passwordHash,
                    PasswordFlag = passwordFlag,
                    IpAddress = ipAddress,
                    DistrictCode = districtCode,
                    DepartmentCode = departmentCode,
                    UserType = userType
                });

                return rows > 0
                    ? Result<bool>.Success(true)
                    : Result<bool>.Failure("Failed to reset password.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to reset password: {ex.Message}");
            }
        }

        public async Task<Result<bool>> ShdoResetPasswordAsync(
        int officerCode, int userType,
        string passwordHash, int passwordFlag, string? ipAddress)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                UPDATE mas_raeo
                SET PASSWORD      = @PasswordHash,
                    password_flag = @PasswordFlag,
                    ip_address     = @IpAddress
                WHERE officer_code   = @OfficerCode
                AND usertype        = @UserType
                """;

                var rows = await connection.ExecuteAsync(sql, new
                {
                    PasswordHash = passwordHash,
                    PasswordFlag = passwordFlag,
                    IpAddress = ipAddress,
                    OfficerCode = officerCode,
                    UserType = userType
                });

                return rows > 0
                    ? Result<bool>.Success(true)
                    : Result<bool>.Failure("Failed to reset password.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to reset password: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RheoResetPasswordAsync(
        int officerCode, int userType,
        string passwordHash, int passwordFlag, string? ipAddress)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                UPDATE mas_raeo
                SET PASSWORD      = @PasswordHash,
                    password_flag = @PasswordFlag,
                    ip_address     = @IpAddress
                WHERE officer_code   = @OfficerCode
                AND usertype        = @UserType
                """;

                var rows = await connection.ExecuteAsync(sql, new
                {
                    PasswordHash = passwordHash,
                    PasswordFlag = passwordFlag,
                    IpAddress = ipAddress,
                    OfficerCode = officerCode,
                    UserType = userType
                });

                return rows > 0
                   ? Result<bool>.Success(true)
                   : Result<bool>.Failure("Failed to reset password.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to reset password: {ex.Message}");
            }
        }
    }
}
