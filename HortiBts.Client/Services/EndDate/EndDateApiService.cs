using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.EndDate;

namespace HortiBts.Client.Services.EndDate
{
    public class EndDateApiService(HttpClient http)
    {
        public async Task<Result<List<EndDateDto>>> GetEndDatesAsync(string type)
        {
            try
            {
                var response = await http.GetAsync($"api/end-date/get-end-dates?type={type}");
                return await ApiResultHelper.ReadResultAsync<List<EndDateDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<EndDateDto>>.Failure($"Failed to fetch end dates: {ex.Message}");
            }
        }

        public async Task<Result<bool>> IsEntryOpenAsync(string module)
        {
            try
            {
                var response = await http.GetAsync($"api/end-date/entry-open?module={module}");
                return await ApiResultHelper.ReadResultAsync<bool>(response);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to check entry status: {ex.Message}");
            }
        }
    }
}
