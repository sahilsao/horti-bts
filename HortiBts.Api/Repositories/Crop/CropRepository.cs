using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Crop;

namespace HortiBts.Api.Repositories.Crop
{

    public class CropRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<CropCategoriesDto>>> GetCropCategoriesAsync()
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    mcc.id AS CropCategoryCode,
                    mcc.subcrop AS CropCategory
                FROM mas_crop_categorys mcc
                ORDER BY mcc.subcrop               
                """;
            var result = await connection.QueryAsync<CropCategoriesDto>(sql);
            return Result<List<CropCategoriesDto>>.Success(result.ToList());

        }

        public async Task<Result<List<CropCategoriesDto>>> GetCropCategoriesByTypeAsync(int type)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    mcc.id AS CropCategoryCode,
                    mcc.subcrop AS CropCategory
                FROM mas_crop_categorys mcc
                WHERE mcc.type=@Type
                ORDER BY mcc.subcrop               
                """;
            var result = await connection.QueryAsync<CropCategoriesDto>(sql, new { Type = type });
            return Result<List<CropCategoriesDto>>.Success(result.ToList());

        }

        public async Task<Result<List<CropDto>>> GetCropByCropCategoryIdAsync(int cropCategoryId)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                 SELECT 
                    crop_code AS CropCode,
                    crop_name_hi AS CropNameHi
                FROM mas_crop
                WHERE crop_category = @CropCategoryId
                ORDER BY crop_name_hi                
                """;
            var result = await connection.QueryAsync<CropDto>(sql, new { CropCategoryId = cropCategoryId });
            return Result<List<CropDto>>.Success(result.ToList());

        }
    }
}
