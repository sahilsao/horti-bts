using System;
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Farmers;

namespace HortiBts.Api.Repositories.Farmers;

public interface IFarmerDetailsFromAgriSocietyByUFIDRepository
{
    Task<Result<List<FarmerDetailsFromAgriSocietyByUFIDDto>>> GetFarmersDetailsFromAgriSocietyByUFIDAsync(int ufId);
}

public class FarmerDetailsFromAgriSocietyByUFIDRepository(IDbConnectionFactory dbFactory, ILogger<FarmerDetailsFromAgriSocietyByUFIDRepository> logger) : IFarmerDetailsFromAgriSocietyByUFIDRepository
{
    public async Task<Result<List<FarmerDetailsFromAgriSocietyByUFIDDto>>> GetFarmersDetailsFromAgriSocietyByUFIDAsync(int ufId)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.NewUfp);
            const string sql = """
                SELECT 
                    a.fs_id AS FsId,
                    a.uf_id AS UfId,
                    a.address AS Address,
                    a.pincode AS Pincode,
                    a.bank_state AS BankState,
                    a.bank_district AS BankDistrict,
                    a.bank_code AS BankCode,
                    mb.bank_name AS BankName,
                    mb.branch_name AS BranchName,
                    a.branch_code AS BranchCode,
                    a.ifsc_code AS IfscCode,
                    a.account_no AS AccountNo,
                    a.membership_no AS MembershipNo,
                    0 AS bd_id,
                    a.society AS Society,
                    a.society AS society_id,
                    a.financial_year AS FinancialYear,
                    a.village_code AS VillageCode,
                    CONCAT(rv.village_name,'-',rv.village_name_hi) AS village_name,
                    rv.SubDistrictCodeCensus AS SubdistrictCode,
                    rb.BlockNameEng AS subdistrict_name,
                    rv.DistCodeCensus AS district_code,
                    rv.DistrictName AS district_name
                FROM farmer_society a
                INNER
                JOIN mas_farmer b ON b.uf_id = a.uf_id
                INNER
                JOIN rev_villages rv ON rv.village_code=a.village_code
                INNER
                JOIN mas_bankbranch mb ON mb.branch_code = a.branch_code
                INNER
                JOIN rev_block rb ON rb.subdistrict_code =rv.SubDistrictCodeCensus
                WHERE a.uf_id = @UfId
                """;

            var result = await connection.QuerySingleOrDefaultAsync<FarmerDetailsFromAgriSocietyByUFIDDto>(
                sql,
                new { UfId = ufId });

            return Result<List<FarmerDetailsFromAgriSocietyByUFIDDto>>.Success(result is null ? [] : [result]);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch farmer details from agri for UF ID {UfId}", ufId);
            return Result<List<FarmerDetailsFromAgriSocietyByUFIDDto>>.Failure($"Failed to fetch farmer details from agri society:  {ex.Message}");
        }
    }
}
