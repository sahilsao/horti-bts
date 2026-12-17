
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.NewRegistration;

namespace HortiBts.Api.Repositories.Registration.NewRegistration;

public interface INewRegistrationRepository
{
    Task<Result<List<BeneficiaryHistoryCheckDto>>> GetBeneficiaryHistoryCheckAsync(string khasraNo, string componentId, string villageCode);
}

public class NewRegistrationRepository(IDbConnectionFactory dbFactory, ILogger<NewRegistrationRepository> logger) : INewRegistrationRepository
{
    public async Task<Result<List<BeneficiaryHistoryCheckDto>>> GetBeneficiaryHistoryCheckAsync(string khasraNo, string componentId, string villageCode)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    e.equipment_id AS EquipmentId,
                    e.hf_id AS HfId,
                    e.fd_id AS FdId,
                    e.uf_id AS UfId,
                    e.village_code AS VillageCode,
                    s.scheme_name AS SchemeName,
                    mc.cname AS Cname,
                    mbt.benefit_name_hi AS BenefitNameHi,
                    e.khasra_no AS attached_khasra,
                    gs.khasra_no AS search_khasra,
                    fy.financial_year AS FinancialYear
                FROM equipment_details_govt_schemes e
                INNER
                JOIN govt_schemes_khasra_details gs ON gs.fd_id=e.fd_id
                INNER
                JOIN mas_scheme_horti s ON s.s_id=e.schcme_id
                AND s.st_id=e.scheme_type
                INNER
                JOIN mas_component_horti mc ON mc.c_id=e.component_id
                INNER
                JOIN mas_benefit_type mbt ON mbt.benefit_type_id=e.benefit_type
                INNER
                JOIN mas_financialyear fy ON fy.id=e.financial_year
                WHERE e.fd_id=0
                AND e.component_id = @ComponentId
                AND gs.khasra_no=@KhasraNo
                AND e.village_code=@VillageCode
                AND e.created_at > DATE_SUB(CURDATE(),INTERVAL 3 YEAR);
                """;
            var result = await connection.QueryAsync<BeneficiaryHistoryCheckDto>(sql, new { KhasraNo = khasraNo, ComponentId = componentId, VillageCode = villageCode });
            return Result<List<BeneficiaryHistoryCheckDto>>.Success(result.ToList());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch beneficiary history for Khasra {KhasraNo}", khasraNo);
            return Result<List<BeneficiaryHistoryCheckDto>>.Failure($"Failed to fetch department officers: {ex.Message}");
        }
    }

}