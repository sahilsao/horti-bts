using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Units;

namespace HortiBts.Client.Services.Units
{
    public class UnitsApiService(HttpClient http)
    {
        public async Task<Result<List<UnitsDto>>> GetUnitsAsync()
        {
            try
            {
                var response = await http.GetAsync("api/units/all-units");
                return await ApiResultHelper.ReadResultAsync<List<UnitsDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<UnitsDto>>.Failure($"Failed to fetch units: {ex.Message}");
            }
        }
    }
}
