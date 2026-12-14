using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.InvalidWords;

namespace HortiBts.Api.Repositories.InvalidWords
{
    public interface IInvalidWordsRepository
    {
        Task<Result<List<InvalidWordsDto>>> GetInvalidWordsAsync();
    }

    public class InvalidWordsRepository(IDbConnectionFactory dbFactory) : IInvalidWordsRepository
    {
        public async Task<Result<List<InvalidWordsDto>>> GetInvalidWordsAsync()
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                    SELECT 
                        id AS Id,
                        invalid_words AS InvalidWords,
                        valid_words AS ValidWords,
                        word_type AS WordType
                    FROM mas_invalid_words
                    """;
                var result = await connection.QueryAsync<InvalidWordsDto>(sql);
                return Result<List<InvalidWordsDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<InvalidWordsDto>>.Failure($"Failed to fetch invalid words: {ex.Message}");
            }
        }        
    }
}
