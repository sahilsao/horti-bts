using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.InvalidWords;

namespace HortiBts.Client.Services.InvalidWords
{
    public class InvalidWordsApiService(HttpClient http)
    {
        public async Task<Result<List<InvalidWordsDto>>> GetInvalidWordsAsync()
        {
            try
            {
                var response = await http.GetAsync("api/invalid-words/all");
                return await ApiResultHelper.ReadResultAsync<List<InvalidWordsDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<InvalidWordsDto>>.Failure($"Failed to fetch invalid words: {ex.Message}");
            }
        }
        
    }
}
