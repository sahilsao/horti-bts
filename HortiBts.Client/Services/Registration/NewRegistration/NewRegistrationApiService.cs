using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.NewRegistration;

namespace HortiBts.Client.Services.NewRegistration
{
    public class NewRegistrationApiService(HttpClient http)
    {
        public async Task<Result<List<BeneficiaryHistoryCheckDto>>> GetBeneficiaryHistoryCheckAsync(int ufId, string khasraNo, string componentId, string villageCode)
        {
            try
            {
                var url = $"api/new-registration/check-beneficiary-last-year-data" +
                            $"?ufId={ufId}&khasraNo={Uri.EscapeDataString(khasraNo)}" +
                            $"&componentId={componentId}&villageCode={villageCode}";
                var response = await http.GetAsync(url);
                return await ApiResultHelper.ReadResultAsync<List<BeneficiaryHistoryCheckDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<BeneficiaryHistoryCheckDto>>.Failure($"Failed to check beneficiary last year data: {ex.Message}");
            }
        }

        public async Task<Result<SubmitApplicationResult>> SubmitApplicationAsync(SubmitApplicationRequest request)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/new-registration/submit", request);
                return await ApiResultHelper.ReadResultAsync<SubmitApplicationResult>(response);
            }
            catch (Exception ex)
            {
                return Result<SubmitApplicationResult>.Failure($"Failed to submit: {ex.Message}");
            }
        }

        public async Task<Result<ApplicationDetailDto>> GetApplicationDetailAsync(ApplicationDetailRequest req)
        {
            try
            {
                var response = await http.PostAsJsonAsync("api/new-registration/application-detail", req);
                return await ApiResultHelper.ReadResultAsync<ApplicationDetailDto>(response);
            }
            catch (Exception ex)
            {
                return Result<ApplicationDetailDto>.Failure($"Failed to load application: {ex.Message}");
            }
        }
    }
}
