using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Districts;

namespace HortiBts.Client.Services.Districts
{
    public class DistrictsApiService(HttpClient http)
    {
        public async Task<Result<List<DistrictsDto>>> GetAllDistrictsAsync()
        {
            try
            {
                var response = await http.GetAsync("api/districts");
                return await ApiResultHelper.ReadResultAsync<List<DistrictsDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<DistrictsDto>>.Failure($"Failed to fetch districts: {ex.Message}");
            }
        }

        public async Task<Result<List<DistrictsDto>>> GetDistrictsByStateCodeAsync(int stateCode)
        {
            try
            {
                var response = await http.GetAsync($"api/districts/by-state-code?statecode={stateCode}");
                return await ApiResultHelper.ReadResultAsync<List<DistrictsDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<DistrictsDto>>.Failure($"Failed to fetch districts: {ex.Message}");
            }
        }
    }
}
