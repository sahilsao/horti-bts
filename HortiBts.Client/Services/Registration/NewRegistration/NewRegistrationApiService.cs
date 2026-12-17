using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.NewRegistration;

namespace HortiBts.Client.Services.NewRegistration
{
    public class NewRegistrationApiService(HttpClient http)
    {
        public async Task<Result<List<BeneficiaryHistoryCheckDto>>> GetBeneficiaryHistoryCheckAsync(string khasraNo, string componentId, string villageCode)
        {
            try
            {
                var response = await http.GetAsync($"api/new-registration/check-beneficiary-last-year-data?khasraNo={khasraNo}&componentId={componentId}&villageCode={villageCode}");
                return await ApiResultHelper.ReadResultAsync<List<BeneficiaryHistoryCheckDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<BeneficiaryHistoryCheckDto>>.Failure($"Failed to check beneficiary last year data: {ex.Message}");
            }
        }

    }
}
