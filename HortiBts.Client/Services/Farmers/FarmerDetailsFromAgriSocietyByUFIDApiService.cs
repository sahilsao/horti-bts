using System;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Farmers;

namespace HortiBts.Client.Services.Farmers;

public class FarmerDetailsFromAgriSocietyByUFIDApiService(HttpClient http)
{
    public async Task<Result<List<FarmerDetailsFromAgriSocietyByUFIDDto>>> GetFarmersDetailsFromAgriSocietyByUFIDAsync(int ufId)
    {
        try
        {
            var response = await http.GetAsync($"api/farmer-details/from-agri-society-by-ufid?UFID={ufId}");
            return await ApiResultHelper.ReadResultAsync<List<FarmerDetailsFromAgriSocietyByUFIDDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<FarmerDetailsFromAgriSocietyByUFIDDto>>.Failure($"Failed to fetch farmer details from agri society: {ex.Message}");
        }
    }
}



