using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;

namespace HortiBts.Api.Repositories.ApplicationVerification.NewApplication;


public class ApproveRejectFarmerApplicationByDDHRepository(MySqlConnectionFactory dbFactory)
{
    public async Task<Result<int>> ApproveRejectFarmerApplicationByDDHAsync(
     int applicationId, int status, string remark, string ipAddress, string userId)
    {
        using var connection = dbFactory.CreateConnection(HortiDb.Bts);

        const string updateSql = """
        UPDATE temp_farmer_application
        SET ddh_remark = @Remark,
            ddh_approval_status = @Status,
            updated_ip_address = @IpAddress,
            updated_by = @UserId
        WHERE application_id = @ApplicationId
          AND rheo_approval_status = 1
          AND status = 1;
        """;

        var affected = await connection.ExecuteAsync(updateSql,
            new { ApplicationId = applicationId, Status = status, Remark = remark, IpAddress = ipAddress, UserId = userId });

        if (affected > 0)
            return Result<int>.Success(affected);

        // nothing updated: find out why, so the message stays specific
        var exists = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM temp_farmer_application WHERE application_id = @ApplicationId",
            new { ApplicationId = applicationId });

        return Result<int>.Failure(exists == 0
            ? "Application not found."
            : "FARMER_NOT_APPROVED_BY_RHEO");

    }
}

