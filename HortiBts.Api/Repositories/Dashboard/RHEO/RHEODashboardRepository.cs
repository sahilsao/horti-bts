using System;
using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Dashboard.RHEO;

namespace HortiBts.Api.Repositories.Dashboard.RHEO;


public interface IRHEODashboardRepository
{
    Task<Result<List<ApplicationRegistrationTrendDto>>> GetApplicationRegistrationTrendAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null);

    Task<Result<List<ApplicationStatusDto>>> GetApplicationRegistrationStatusAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null);

    Task<Result<List<ApplicationCategoryDto>>> GetApplicationCategoryCountAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null);

    Task<Result<List<ApplicationSchemeDto>>> GetApplicationSchemeCountAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null);

    Task<Result<List<RecentApplicationDto>>> GetRecentApplicationsAsync(
    int financialYear,
    int? districtCode,
    int? subDistrictCode,
    int? officerCode,
    int? villageCode);
}
public class RHEODashboardRepository(IDbConnectionFactory dbFactory) : IRHEODashboardRepository
{
    public async Task<Result<List<ApplicationRegistrationTrendDto>>> GetApplicationRegistrationTrendAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            const string sql = """
            SELECT
                CONCAT(
                    MONTHNAME(fa.created_at),
                    '-',
                    YEAR(fa.created_at)
                ) AS Month,
                COUNT(DISTINCT fa.application_id) AS Count

            FROM temp_farmer_application fa

            INNER JOIN view_all_villages v
                ON fa.village_code = v.village_code

            WHERE fa.status = 1
              AND fa.financial_year = @FinancialYear
              AND (@DistrictCode IS NULL OR v.DistCodeCensus = @DistrictCode)
              AND (@SubDistrictCode IS NULL OR v.subdistrict_code = @SubDistrictCode)
              AND (@VillageCode IS NULL OR v.village_code = @VillageCode)
              AND (
                    @OfficerCode IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM officer_village_details ov
                        WHERE ov.village_code = fa.village_code
                          AND ov.officer_code = @OfficerCode
                    )
                  )

            GROUP BY
                YEAR(fa.created_at),
                MONTH(fa.created_at),
                MONTHNAME(fa.created_at)

            ORDER BY
                YEAR(fa.created_at),
                MONTH(fa.created_at);
            """;

            var result = await connection.QueryAsync<ApplicationRegistrationTrendDto>(
                sql,
                new
                {
                    FinancialYear = financialYear,
                    DistrictCode = districtCode,
                    SubDistrictCode = subDistrictCode,
                    OfficerCode = officerCode,
                    VillageCode = villageCode
                });

            return Result<List<ApplicationRegistrationTrendDto>>.Success(result.ToList());
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationRegistrationTrendDto>>.Failure(
                $"Failed to fetch application trend: {ex.Message}");
        }
    }

    public async Task<Result<List<ApplicationStatusDto>>> GetApplicationRegistrationStatusAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            const string sql = """
            SELECT
                COUNT(fa.application_id) AS Total,

                SUM(
                    CASE
                        WHEN fa.rheo_approval_status = 1
                         AND fa.ddh_approval_status = 1
                        THEN 1 ELSE 0
                    END
                ) AS Approved,

                SUM(
                    CASE
                        WHEN fa.rheo_approval_status = 2
                          OR fa.ddh_approval_status = 2
                        THEN 1 ELSE 0
                    END
                ) AS Rejected,

                SUM(
                    CASE
                        WHEN fa.rheo_approval_status = 0
                          OR (
                              fa.rheo_approval_status = 1
                              AND fa.ddh_approval_status = 0
                          )
                        THEN 1 ELSE 0
                    END
                ) AS Pending

            FROM temp_farmer_application fa

            INNER JOIN view_all_villages v
                ON fa.village_code = v.village_code

            WHERE fa.status = 1
              AND fa.financial_year = @FinancialYear
              AND (@DistrictCode IS NULL OR v.DistCodeCensus = @DistrictCode)
              AND (@SubDistrictCode IS NULL OR v.subdistrict_code = @SubDistrictCode)
              AND (@VillageCode IS NULL OR v.village_code = @VillageCode)
              AND (
                    @OfficerCode IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM officer_village_details ov
                        WHERE ov.village_code = fa.village_code
                          AND ov.officer_code = @OfficerCode
                    )
              )
            """;

            var result = await connection.QuerySingleAsync<ApplicationStatusDto>(
                sql,
                new
                {
                    FinancialYear = financialYear,
                    DistrictCode = districtCode,
                    SubDistrictCode = subDistrictCode,
                    OfficerCode = officerCode,
                    VillageCode = villageCode
                });

            return Result<List<ApplicationStatusDto>>.Success([result]);
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationStatusDto>>.Failure(
                $"Failed to fetch application status: {ex.Message}");
        }
    }

    public async Task<Result<List<ApplicationCategoryDto>>> GetApplicationCategoryCountAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            const string sql = """
            SELECT
                c.caste_name AS Category,
                COUNT(DISTINCT fa.application_id) AS Count
            FROM temp_farmer_application fa
            INNER JOIN mas_farmer_horti mf
                ON fa.uf_id = mf.uf_id
            INNER JOIN view_all_villages v
                ON fa.village_code = v.village_code
            INNER JOIN mas_caste c
                ON c.caste_code = mf.category
            WHERE fa.status = 1
                AND fa.financial_year = @FinancialYear
                AND (@DistrictCode IS NULL OR v.DistCodeCensus = @DistrictCode)
                AND (@SubDistrictCode IS NULL OR v.subdistrict_code = @SubDistrictCode)
                AND (@VillageCode IS NULL OR v.village_code = @VillageCode)
                AND (
                    @OfficerCode IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM officer_village_details ov
                        WHERE ov.village_code = fa.village_code
                            AND ov.officer_code = @OfficerCode
                    )
                )
            GROUP BY mf.category, c.caste_name
            ORDER BY c.caste_name;
            """;

            var result = await connection.QueryAsync<ApplicationCategoryDto>(sql, new
            {
                FinancialYear = financialYear,
                DistrictCode = districtCode,
                SubDistrictCode = subDistrictCode,
                OfficerCode = officerCode,
                VillageCode = villageCode
            });

            return Result<List<ApplicationCategoryDto>>.Success(result.ToList());
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationCategoryDto>>.Failure(
                $"Failed to fetch application category count: {ex.Message}");
        }
    }

    public async Task<Result<List<ApplicationSchemeDto>>> GetApplicationSchemeCountAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            const string sql = """
            SELECT
                msh.scheme_name AS SchemeName,
                COUNT(tsd.sd_id) AS Count
            FROM temp_scheme_details tsd
            INNER JOIN mas_scheme_horti msh
                ON tsd.scheme_id = msh.s_id
            INNER JOIN temp_farmer_application fa
                ON tsd.application_id = fa.application_id
            INNER JOIN view_all_villages v
                ON fa.village_code = v.village_code
            WHERE fa.status = 1
                AND fa.financial_year = @FinancialYear
                AND (@DistrictCode IS NULL OR v.DistCodeCensus = @DistrictCode)
                AND (@SubDistrictCode IS NULL OR v.subdistrict_code = @SubDistrictCode)
                AND (@VillageCode IS NULL OR v.village_code = @VillageCode)
                AND (
                    @OfficerCode IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM officer_village_details ov
                        WHERE ov.village_code = fa.village_code
                            AND ov.officer_code = @OfficerCode
                    )
                )
            GROUP BY msh.s_id, msh.scheme_name
            ORDER BY msh.scheme_name;
            """;

            var result = await connection.QueryAsync<ApplicationSchemeDto>(sql, new
            {
                FinancialYear = financialYear,
                DistrictCode = districtCode,
                SubDistrictCode = subDistrictCode,
                OfficerCode = officerCode,
                VillageCode = villageCode
            });

            return Result<List<ApplicationSchemeDto>>.Success(result.ToList());
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationSchemeDto>>.Failure(
               $"Failed to fetch application scheme count: {ex.Message}");
        }
    }

    public async Task<Result<List<RecentApplicationDto>>> GetRecentApplicationsAsync(
    int financialYear,
    int? districtCode,
    int? subDistrictCode,
    int? officerCode,
    int? villageCode)
    {
        try
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);

            const string sql = """
            SELECT
                fa.application_id AS ApplicationId,
                mf.farmer_name_eng AS FarmerName,
                v.village_name AS VillageName,
                msh.scheme_name AS SchemeName,
                fa.created_at AS CreatedAt,
                CASE
                    WHEN fa.rheo_approval_status = 1
                         AND fa.ddh_approval_status = 1 THEN 'Approved'
                    WHEN fa.rheo_approval_status = 2
                         OR fa.ddh_approval_status = 2 THEN 'Rejected'
                    ELSE 'Pending'
                END AS Status
            FROM temp_farmer_application fa
            INNER JOIN mas_farmer_horti mf
                ON fa.uf_id = mf.uf_id
            INNER JOIN view_all_villages v
                ON fa.village_code = v.village_code
            INNER JOIN temp_scheme_details tsd
                ON fa.application_id = tsd.application_id
            INNER JOIN mas_scheme_horti msh
                ON tsd.scheme_id = msh.s_id
            WHERE fa.status = 1
                AND fa.financial_year = @FinancialYear
                AND (@DistrictCode IS NULL OR fa.district_code = @DistrictCode)
                AND (@SubDistrictCode IS NULL OR fa.subdistrict_code = @SubDistrictCode)
                AND (@VillageCode IS NULL OR fa.village_code = @VillageCode)
                AND (
                    @OfficerCode IS NULL
                    OR EXISTS (
                        SELECT 1
                        FROM officer_village_details ov
                        WHERE ov.village_code = fa.village_code
                            AND ov.officer_code = @OfficerCode
                    )
                )
            ORDER BY fa.created_at DESC
            LIMIT 10;
            """;

            var result = (await connection.QueryAsync<RecentApplicationDto>(
                sql, new
                {
                    FinancialYear = financialYear,
                    DistrictCode = districtCode,
                    SubDistrictCode = subDistrictCode,
                    OfficerCode = officerCode,
                    VillageCode = villageCode
                }));

            return Result<List<RecentApplicationDto>>.Success(result.ToList());
        }
        catch (Exception ex)
        {
            return Result<List<RecentApplicationDto>>.Failure(
                $"Failed to fetch recent applications: {ex.Message}");
        }
    }
}
