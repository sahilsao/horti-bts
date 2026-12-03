using System;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Registration.BacklogRegistration;

namespace HortiBts.Client.Services.Registration.BacklogRegistration;

public class FarmerLandDetailsByHfidApiService(HttpClient http)
{
    public async Task<Result<List<FarmerLandDetailsByHFIDDto>>> GetFarmerLandDetailsByHFIDAsync(int hfId, int officerCode, int financialYear, string villageType)
    {
        try
        {
            var response = await http.GetAsync($"api/farmers-land-details-by-hfid?hfId={hfId}&officerCode={officerCode}&financialYear={financialYear}&villageType={villageType}");
            return await ApiResultHelper.ReadResultAsync<List<FarmerLandDetailsByHFIDDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<FarmerLandDetailsByHFIDDto>>.Failure($"Failed to fetch farmer land details by HFID: {ex.Message}");
        }
    }   

}
