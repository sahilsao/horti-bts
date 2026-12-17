using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.EndDate;

namespace HortiBts.Api.Repositories.EndDate
{
    public interface IEndDateRepository
    {
        /// <summary>Returns all end dates</summary>
        Task<Result<List<EndDateDto>>> GetEndDatesAsync(string type);
        /// <summary>Checks if entry is open for a specific module</summary>
        Task<Result<bool>> IsEntryOpenAsync(string module);
    }

    public class EndDateRepository(IDbConnectionFactory dbFactory) : IEndDateRepository
    {
        public async Task<Result<List<EndDateDto>>> GetEndDatesAsync(string type)
        {
            try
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
            catch (Exception ex)
            {
                return Result<List<EndDateDto>>.Failure($"Failed to fetch end date of type {type}: {ex.Message}");
            }
        }

        public async Task<Result<bool>> IsEntryOpenAsync(string module)
        {
            try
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
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check entry status for module {module}: {ex.Message}");
            }
        }
    }
}

