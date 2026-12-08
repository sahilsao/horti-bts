using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.BacklogRegistration;

namespace HortiBts.Client.Services.Registration.BacklogRegistration;

public class KhasraUsageApiService(HttpClient http)
{
    public async Task<Result<List<KhasraUsageDto>>> GetKhasraUsageAsync(int villageCode, string khasraNo, int financialYear)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/farmer-details/khasra-usage?villageCode={villageCode}&khasraNo={Uri.EscapeDataString(khasraNo)}&financialYear={financialYear}");
            return await ApiResultHelper.ReadResultAsync<List<KhasraUsageDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<KhasraUsageDto>>.Failure($"Failed to check khasra: {ex.Message}");
        }
    }

}
