using System;
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Farmers;

namespace HortiBts.Api.Repositories.Farmers;

public interface IFarmerDetailsByAadhaarRepository
{
    /// <summary>Returns farmers basic details</summary>
    Task<Result<List<FarmerDetailsByAadhaarDto>>> GetFarmersDetailsByAadhaarAsync(long aadharNumber);
    Task<Result<List<FarmerDetailsFromAgriSocietyByAadhaarDto>>> GetFarmersDetailsFromAgriSocietyByAadhaarAsync(long aadharNumber);
}

public class FarmerDetailsByAadhaarRepository(IDbConnectionFactory dbFactory, ILogger<FarmerDetailsByAadhaarRepository> logger) : IFarmerDetailsByAadhaarRepository
{
    public async Task<Result<List<FarmerDetailsByAadhaarDto>>> GetFarmersDetailsByAadhaarAsync(long aadharNumber)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    b.category AS Category,
                    b.subcategory AS Subcategory,
                    a.membership_no AS MembershipNo,
                    b.dob AS Dob,
                    b.aadhar_number AS AadharNumber,
                    b.hf_id AS HfId,
                    b.uf_id AS UfId,
                    b.po_farmercode AS PoFarmercode,
                    b.farmer_name_eng AS FarmerNameEng,
                    b.farmer_name_hi AS FarmerNameHi,
                    b.relation AS Relation,
                    b.father_name AS FatherName,
                    b.gender AS Gender,
                    b.mobile_no AS MobileNo,
                    b.data_source AS DataSource
                FROM mas_farmer_horti b
                LEFT JOIN farmer_detail_horti a ON b.hf_id = a.hf_id
                WHERE b.aadhar_number= @AadharNumber
                ORDER BY membership_no DESC LIMIT 1
                """;

            var result = await connection.QuerySingleOrDefaultAsync<FarmerDetailsByAadhaarDto>(
                sql,
                new { AadharNumber = aadharNumber });

            return Result<List<FarmerDetailsByAadhaarDto>>.Success(result is null ? [] : [result]);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch farmer details for Aadhaar {AadhaarNumber}", aadharNumber);
            return Result<List<FarmerDetailsByAadhaarDto>>.Failure($"Failed to fetch farmer details: {ex.Message}");
        }
    }

    public async Task<Result<List<FarmerDetailsFromAgriSocietyByAadhaarDto>>> GetFarmersDetailsFromAgriSocietyByAadhaarAsync(long aadharNumber)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    b.category AS Category,
                    b.subcategory AS Subcategory,
                    b.dob AS Dob,
                    b.aadhar_number AS AadharNumber,
                    b.uf_id AS UfId,
                    0 AS hf_id,
                    b.po_farmercode AS PoFarmercode,
                    b.farmer_name_eng AS FarmerNameEng,
                    b.farmer_name_hi AS FarmerNameHi,
                    b.relation AS Relation,
                    b.father_name AS FatherName,
                    b.gender AS Gender,
                    b.mobile_no AS MobileNo,
                    'RGKNY' AS DataSource
                FROM mas_farmer b
                WHERE b.aadhar_number= @AadharNumber
                ORDER BY b.farmer_name_eng DESC LIMIT 1
                """;

            var result = await connection.QuerySingleOrDefaultAsync<FarmerDetailsFromAgriSocietyByAadhaarDto>(
                sql,
                new { AadharNumber = aadharNumber });

            return Result<List<FarmerDetailsFromAgriSocietyByAadhaarDto>>.Success(result is null ? [] : [result]);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch farmer details from agri for Aadhaar {AadhaarNumber}", aadharNumber);
            return Result<List<FarmerDetailsFromAgriSocietyByAadhaarDto>>.Failure($"Failed to fetch farmer details from agri society:  {ex.Message}");
        }
    }
}
