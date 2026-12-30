using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Machinery;

namespace HortiBts.Api.Repositories.Machinery
{


    public class MachineryRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<MachineryDto>>> GetAllMachineryAsync()
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    mm.item_code AS ItemCode,
                    mm.item_name_en AS ItemNameEn,
                    mm.item_name_hi AS ItemNameHi
                FROM mas_item mm
                WHERE mm.flag=1
                """;
            var result = await connection.QueryAsync<MachineryDto>(sql);
            return Result<List<MachineryDto>>.Success(result.ToList());

        }

        public async Task<Result<List<MachineryCategoryDto>>> GetMachineryCategoryByItemCodeAsync(int itemCode)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    mc.itemcategory_code AS ItemcategoryCode,
                    mc.itemcategory_name_en AS ItemcategoryNameEn,
                    mc.itemcategory_name_hi AS ItemcategoryNameHi
                FROM mas_itemcategory mc
                WHERE mc.flag = 1
                AND mc.item_code=@itemCode
                """;
            var result = await connection.QueryAsync<MachineryCategoryDto>(sql, new { itemCode });
            return Result<List<MachineryCategoryDto>>.Success(result.ToList());

        }
    }
}
