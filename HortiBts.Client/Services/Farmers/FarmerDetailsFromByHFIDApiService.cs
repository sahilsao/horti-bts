using System;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Farmers;

namespace HortiBts.Client.Services.Farmers;

public class FarmerDetailsByHFIDApiService(HttpClient http)
{
    public async Task<Result<List<FarmerDetailsByHFIDDto>>> GetFarmersDetailsByHFIDAsync(int hfId)
    {
        try
        {
            var response = await http.GetAsync($"api/farmer-details/from-farmer-society-by-hfid?HFID={hfId}");
            return await ApiResultHelper.ReadResultAsync<List<FarmerDetailsByHFIDDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<FarmerDetailsByHFIDDto>>.Failure($"Failed to fetch farmer details from farmer society: {ex.Message}");
        }
    }
}



