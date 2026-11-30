using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Categories;
using MySqlConnector;

namespace HortiBts.Api.Repositories.Categories
{
    public interface ICategoriesRepository
    {
        Task<Result<List<CategoriesDto>>> GetCategoriesAsync();
        Task<Result<List<SubCategoriesDto>>> GetSubCategoriesAsync(int casteCode);
    }
    public class CategoriesRepository(IDbConnectionFactory dbFactory) : ICategoriesRepository
    {
        public async Task<Result<List<CategoriesDto>>> GetCategoriesAsync()
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                SELECT DISTINCT
                    mc.caste_code AS CasteCode,
                    mc.caste_name AS CasteName
                FROM mas_caste AS mc
                ORDER BY mc.caste_code desc                
                """;
                var result = await connection.QueryAsync<CategoriesDto>(sql);
                return Result<List<CategoriesDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<CategoriesDto>>.Failure($"Failed to fetch categories: {ex.Message}");
            }
        }

        public async Task<Result<List<SubCategoriesDto>>> GetSubCategoriesAsync(int casteCode)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                 SELECT
                    subcaste_code AS SubcasteCode,
                    subcaste_name AS SubcasteName
                FROM mas_caste
                WHERE (@CasteCode = 0 OR caste_code = @CasteCode)
                ORDER BY subcaste_name                
                """;
                var result = await connection.QueryAsync<SubCategoriesDto>(sql, new { CasteCode = casteCode });
                return Result<List<SubCategoriesDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<SubCategoriesDto>>.Failure($"Failed to fetch subcategories: {ex.Message}");
            }
        }

    }
}
