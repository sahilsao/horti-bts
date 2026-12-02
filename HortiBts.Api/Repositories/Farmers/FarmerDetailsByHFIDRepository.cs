using System;
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Farmers;

namespace HortiBts.Api.Repositories.Farmers;

public interface IFarmerDetailsByHFIDRepository
{
    Task<Result<List<FarmerDetailsByHFIDDto>>> GetFarmersDetailsByHFIDAsync(int hfId);
}

public class FarmerDetailsByHFIDRepository(IDbConnectionFactory dbFactory, ILogger<FarmerDetailsByHFIDRepository> logger) : IFarmerDetailsByHFIDRepository
{
    public async Task<Result<List<FarmerDetailsByHFIDDto>>> GetFarmersDetailsByHFIDAsync(int hfId)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.NewUfp);
            const string sql = """
                SELECT 
                    a.hf_id AS HfId,
                    a.fd_id AS FdId,
                    a.fs_id AS FsId,
                    a.uf_id AS UfId,
                    a.address AS Address,
                    a.house_no AS HouseNo,
                    a.ward_no AS WardNo,
                    a.pincode AS Pincode,
                    bd.bank_state AS BankState,
                    bd.bank_district AS BankDistrict,
                    bd.bank_code AS BankCode,
                    mb.bank_name AS BankName,
                    mb.branch_name AS BranchName,
                    bd.branch_code AS BranchCode,
                    bd.ifsc_code AS IfscCode,
                    bd.account_no AS AccountNo,
                    a.membership_no AS MembershipNo,
                    bd.bd_id AS BdId,
                    a.society_id AS SocietyId,
                    a.financial_year AS FinancialYear,
                    a.village_code AS VillageCode,
                    CONCAT(rv.village_name,'-',rv.village_name_hi) AS village_name,
                    rv.SubDistrictCodeCensus AS SubdistrictCode,
                    rb.BlockNameEng AS subdistrict_name,
                    rv.DistCodeCensus AS district_code,
                    rv.DistrictName AS district_name
                FROM farmer_detail_horti a
                INNER
                JOIN bank_detail_horti bd ON bd.fd_id=a.fd_id
                INNER
                JOIN mas_farmer_horti b ON b.hf_id = a.hf_id
                INNER
                JOIN rev_villages rv ON rv.village_code=a.village_code
                LEFT
                JOIN mas_bankbranch mb ON mb.branch_code = bd.branch_code
                INNER
                JOIN rev_block rb ON rb.subdistrict_code =rv.SubDistrictCodeCensus
                WHERE a.hf_id = @HfId
                ORDER BY rv.village_name ASC
                """;

            var result = await connection.QuerySingleOrDefaultAsync<FarmerDetailsByHFIDDto>(
                sql,
                new { HfId = hfId });

            return Result<List<FarmerDetailsByHFIDDto>>.Success(result is null ? [] : [result]);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch farmer details from agri for HF ID {HfId}", hfId);
            return Result<List<FarmerDetailsByHFIDDto>>.Failure($"Failed to fetch farmer details from agri society:  {ex.Message}");
        }
    }
}
