using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.EndDate;

namespace HortiBts.Api.Repositories.EndDate
{


    public class EndDateRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<EndDateDto>>> GetEndDatesAsync(string type)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT enddatetime,
                    NOW() AS db_now,
                    CASE WHEN NOW() <= enddatetime THEN 1 ELSE 0 END AS IsOpen
                FROM enddate
                WHERE `TYPE` = @type
                """;
            var result = await connection.QueryAsync<EndDateDto>(sql, new { type });
            return Result<List<EndDateDto>>.Success(result.ToList());

        }

        public async Task<Result<bool>> IsEntryOpenAsync(string module)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Bts);
            const string sql = """
                SELECT enddatetime,
                    NOW() AS db_now,
                    CASE WHEN NOW() <= enddatetime THEN 1 ELSE 0 END AS IsOpen
                FROM enddate
                WHERE `TYPE` = @module
                """;
            var result = await connection.QueryAsync<EndDateDto>(sql, new { module });
            return Result<bool>.Success(result.Any() && result.First().IsOpen == 1);

        }
    }
}

