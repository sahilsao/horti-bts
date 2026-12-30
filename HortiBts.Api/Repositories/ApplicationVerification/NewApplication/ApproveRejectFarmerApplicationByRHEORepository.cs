using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;

namespace HortiBts.Api.Repositories.ApplicationVerification.NewApplication;

public class ApproveRejectFarmerApplicationByRHEORepository(MySqlConnectionFactory dbFactory)
{
    public async Task<Result<int>> ApproveRejectFarmerApplicationByRHEOAsync(
    int applicationId, int status, string remark, string ipAddress, string userId)
    {
        using var connection = dbFactory.CreateConnection(HortiDb.Bts);

        const string updateSql = """
        UPDATE temp_farmer_application
        SET rheo_remark = @Remark,
            rheo_approval_status = @Status,
            updated_ip_address = @IpAddress,
            updated_by = @UserId
        WHERE application_id = @ApplicationId
          AND rheo_approval_status = 0
          AND status = 1;
        """;

        var affected = await connection.ExecuteAsync(updateSql,
            new { ApplicationId = applicationId, Status = status, Remark = remark, IpAddress = ipAddress, UserId = userId });

        if (affected > 0)
            return Result<int>.Success(affected);

        // nothing updated: say why
        var current = await connection.QueryFirstOrDefaultAsync<int?>(
            "SELECT rheo_approval_status FROM temp_farmer_application WHERE application_id = @ApplicationId",
            new { ApplicationId = applicationId });

        return Result<int>.Failure(current is null
            ? "Application not found."
            : "This application has already been processed.");
    }
}

