using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Units;

namespace HortiBts.Api.Repositories.Units
{


    public class UnitRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<UnitsDto>>> GetUnitsAsync()
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT 
                    unit_id AS UnitId,
                    unit_name AS UnitName,
                    benefit_type_id AS BenefitTypeId,
                    upload_date AS UploadDate,
                    flag AS Flag
                FROM mas_units WHERE flag = 'Y' ORDER BY unit_id
                """;
            var result = await connection.QueryAsync<UnitsDto>(sql);
            return Result<List<UnitsDto>>.Success(result.ToList());

        }
    }
}