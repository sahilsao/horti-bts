using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;

namespace HortiBts.Api.Repositories.ApplicationVerification.OldApplication;


public class ApproveRejectOldFarmerApplicationByDDHRepository(MySqlConnectionFactory dbFactory)
{
    public async Task<Result<int>> ApproveRejectOldFarmerApplicationByDDHAsync(
    int sdId,
    int financialYear,
    int status,
    string remark,
    string ipAddress,
    string userId)
    {
        using var connection = dbFactory.CreateConnection(HortiDb.Bts);

        const string updateSql = """
        UPDATE app_scheme_details
        SET status = @Status,
            remark = @Remark,
            updated_by = @UserId
        WHERE sd_id = @SdId
          AND financial_year = @FinancialYear
        """;

        var affected = await connection.ExecuteAsync(updateSql, new
        {
            SdId = sdId,
            FinancialYear = financialYear,
            Status = status,
            Remark = remark,
            UserId = userId,
            IpAddress = ipAddress
        });

        return affected > 0
            ? Result<int>.Success(affected)
            : Result<int>.Failure("Application not found or already processed.");
    }
}
