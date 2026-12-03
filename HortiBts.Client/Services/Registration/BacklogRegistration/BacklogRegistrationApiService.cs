using System;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.BacklogRegistration;

namespace HortiBts.Client.Services.Registration.BacklogRegistration;

public class BacklogRegistrationApiService(HttpClient http)
{
    public async Task<Result<SaveFarmerBasicBacklogRegistrationResponse>> SaveFarmerBasicBacklogRegistrationAsync(SaveFarmerBasicBacklogRegistrationRequest request)
    {
        try
        {
            var response = await http.PostAsJsonAsync("api/farmer-registration/backlog", request);
            return await ApiResultHelper.ReadResultAsync<SaveFarmerBasicBacklogRegistrationResponse>(response);
        }
        catch (Exception ex)
        {
            return Result<SaveFarmerBasicBacklogRegistrationResponse>.Failure($"Failed to save farmer: {ex.Message}");
        }
    }

    public async Task<Result<bool>> IsEntryOpenAsync()   // wraps getEndDate/HR
    {
        try
        {
            var response = await http.GetAsync("api/end-date/entry-open?module=HR");
            return await ApiResultHelper.ReadResultAsync<bool>(response);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure(ex.Message);
        }
    }   

}
