using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.SubDistricts;

namespace HortiBts.Api.Repositories.SubDistricts
{


    public class SubDistrictsRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<SubDistrictsDto>>> GetSubDistrictsAsync(string DistrictCode)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    rb.subdistrict_code AS SubDistrictCode,
                    rb.BlockNameEng AS SubDistrictName,
                    rb.BlockNameHin AS SubDistrictNameHi
                FROM rev_block rb
                WHERE rb.DistCodeCensus=@DistrictCode
                ORDER BY rb.BlockNameEng
                """;
            var result = await connection.QueryAsync<SubDistrictsDto>(sql, new { DistrictCode = DistrictCode });
            return Result<List<SubDistrictsDto>>.Success(result.ToList());

        }
    }
}
