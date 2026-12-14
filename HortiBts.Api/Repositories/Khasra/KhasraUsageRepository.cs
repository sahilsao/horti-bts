using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Khasra;

namespace HortiBts.Api.Repositories.Khasra;

public interface IKhasraUsageRepository
{
    Task<Result<List<KhasraUsageDto>>> GetKhasraUsageForBacklogRegistrationAsync(int villageCode, string khasraNo, int financialYear);
    Task<Result<List<KhasraUsageDto>>> GetKhasraUsageForNewRegistrationAsync(int villageCode, string khasraNo, int financialYear);
}

public class KhasraUsageRepository(IDbConnectionFactory dbFactory, ILogger<KhasraUsageRepository> logger) : IKhasraUsageRepository
{
    public async Task<Result<List<KhasraUsageDto>>> GetKhasraUsageForBacklogRegistrationAsync(int villageCode, string khasraNo, int financialYear)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
            SELECT ld.ld_id AS LdId,
                   ms.farmer_name_hi AS Fname,
                   ms.uf_id AS UfId,
                   ld.village_code AS VillageCode,
                   ld.area AS Area,
                   ld.khasra_no AS KhasraNo,
                   ld.basra_no AS BasraNo,
                   ld.vsr_no AS VsrNo
            FROM land_details_horti AS ld
            INNER JOIN mas_farmer_horti ms ON ld.uf_id = ms.uf_id
            WHERE ld.village_code = @VillageCode
              AND ld.khasra_no = @KhasraNo
              AND ld.financial_year = @FinancialYear
            """;

            var khasra = khasraNo.Replace('-', '/');
            var rows = await connection.QueryAsync<KhasraUsageDto>(sql,
                new { VillageCode = villageCode, KhasraNo = khasra, FinancialYear = financialYear });

            return Result<List<KhasraUsageDto>>.Success(rows.ToList());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Khasra usage check failed for {Khasra} in village {Village}", khasraNo, villageCode);
            return Result<List<KhasraUsageDto>>.Failure($"Failed to check khasra: {ex.Message}");
        }
    }

    public async Task<Result<List<KhasraUsageDto>>> GetKhasraUsageForNewRegistrationAsync(int villageCode, string khasraNo, int financialYear)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
            SELECT 
                ld.ld_id AS LdId,
                ms.farmer_name_hi AS fname,
                ms.uf_id AS UfId,
                ld.village_code AS VillageCode,
                ld.area AS Area,
                ld.khasra_no AS KhasraNo,
                ld.basra_no AS BasraNo,
                ld.vsr_no AS VsrNo
            FROM temp_land_details AS ld
            INNER
            JOIN temp_mas_farmer ms ON ld.uf_id = ms.uf_id
            WHERE ld.village_code = @VillageCode
              AND ld.khasra_no = @KhasraNo
              AND ld.financial_year = @FinancialYear
            """;

            var khasra = khasraNo.Replace('-', '/');
            var rows = await connection.QueryAsync<KhasraUsageDto>(sql,
                new { VillageCode = villageCode, KhasraNo = khasra, FinancialYear = financialYear });

            return Result<List<KhasraUsageDto>>.Success(rows.ToList());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Khasra usage check failed for {Khasra} in village {Village}", khasraNo, villageCode);
            return Result<List<KhasraUsageDto>>.Failure($"Failed to check khasra: {ex.Message}");
        }
    }
}
