using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Khasra;

namespace HortiBts.Client.Services.Khasra;

public class KhasraUsageApiService(HttpClient http)
{
    public async Task<Result<List<KhasraUsageDto>>> GetKhasraUsageForBacklogRegistrationAsync(int villageCode, string khasraNo, int financialYear)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/farmer-details/khasra-usage-for-backlog-registration?villageCode={villageCode}&khasraNo={Uri.EscapeDataString(khasraNo)}&financialYear={financialYear}");
            return await ApiResultHelper.ReadResultAsync<List<KhasraUsageDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<KhasraUsageDto>>.Failure($"Failed to check khasra: {ex.Message}");
        }
    }

    public async Task<Result<List<KhasraUsageDto>>> GetKhasraUsageForNewRegistrationAsync(int villageCode, string khasraNo, int financialYear)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/farmer-details/khasra-usage-for-new-registration?villageCode={villageCode}&khasraNo={Uri.EscapeDataString(khasraNo)}&financialYear={financialYear}");
            return await ApiResultHelper.ReadResultAsync<List<KhasraUsageDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<KhasraUsageDto>>.Failure($"Failed to check khasra: {ex.Message}");
        }
    }

}
