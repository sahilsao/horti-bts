using System;
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Farmers;
using HortiBts.Shared.Dtos.Registration.BacklogRegistration;

namespace HortiBts.Api.Repositories.Registration.BacklogRegistration;

public interface IFarmerLandDetailsByHFIDRepository
{
    Task<Result<List<FarmerLandDetailsByHFIDDto>>> GetFarmersLandDetailsByHFIDAsync(int hfId, int officerCode, int financialYear, string villageType);
}

public class FarmerLandDetailsByHFIDRepository(IDbConnectionFactory dbFactory, ILogger<FarmerLandDetailsByHFIDRepository> logger) : IFarmerLandDetailsByHFIDRepository
{
    public async Task<Result<List<FarmerLandDetailsByHFIDDto>>> GetFarmersLandDetailsByHFIDAsync(int hfId, int officerCode, int financialYear, string villageType)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    srno AS Srno,
                    aa.cnt AS Cnt,
                    ld.ld_id AS LdId,
                    ld.hf_id AS HfId,
                    ld.uf_id AS UfId,
                    mf.farmer_name_eng AS FarmerNameEng,
                    mv.village_code AS VillageCode,
                    mv.VLocation AS vlocationcode,
                    mv.VSrno AS Vsrno,
                    mv.village_name AS village_name,
                    ld.booklet_no AS BookletNo,
                    CASE WHEN ld.sinchit_asinchit=1 THEN 'सिंचित' WHEN ld.sinchit_asinchit=2 THEN 'असिंचित' END AS sinchit_asinchit,
                    ms.sichai_name AS SichaiName,
                    ld.patwari_halka AS PatwariHalka,
                    ld.khasra_no AS KhasraNo,
                    ld.area AS Area,
                    is_verified AS verify,
                    CASE WHEN ld.is_verified = 1 THEN 'भू-अभिलेख से सत्यापित' ELSE 'अभी तक सत्यापित नहीं हुआ है' END AS is_verified,
                    ld.serarch_bykhasra_no AS SerarchBykhasraNo,
                    ld.ownertype AS Ownertype,
                    ld.bhuiyanlastupdatedon AS Bhuiyanlastupdatedon
                FROM land_details_horti ld
                INNER
                JOIN mas_farmer_horti mf ON mf.hf_id=ld.hf_id
                AND mf.hf_id= @HfId
                LEFT
                JOIN rev_villages mv ON mv.village_code=ld.village_code
                OR mv.VSrno=ld.vsr_no
                LEFT
                JOIN mas_sichai ms ON ms.sichai_id=ld.sichai_id
                LEFT
                JOIN (
                SELECT 
                    ROW_NUMBER() OVER (
                ORDER BY cd.hf_id) AS srno, cd.hf_id, COUNT(cd.hf_id) AS cnt
                FROM land_details_horti cd
                WHERE cd.hf_id= @HfId
                AND cd.type=@VillageType
                GROUP BY cd.hf_id) aa ON aa.hf_id=ld.hf_id
                WHERE ld.type=@VillageType
                AND ld.rheo_id=@OfficerCode
                AND ld.financial_year=@financialYear
                ORDER BY ld.hf_id
                """;
       

            var result = await connection.QuerySingleOrDefaultAsync<FarmerLandDetailsByHFIDDto>(
                sql,
                new { HfId = hfId, OfficerCode = officerCode, FinancialYear = financialYear, VillageType = villageType });

            return Result<List<FarmerLandDetailsByHFIDDto>>.Success(result is null ? [] : [result]);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch farmer details from agri for HF ID {HfId}", hfId);
            return Result<List<FarmerLandDetailsByHFIDDto>>.Failure($"Failed to fetch farmer details from agri society:  {ex.Message}");
        }
    }
}
