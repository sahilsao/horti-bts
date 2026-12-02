using System;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Farmers;

namespace HortiBts.Client.Services.Farmers;

public class FarmerDetailsByAadhaarApiService(HttpClient http)
{
    public async Task<Result<List<FarmerDetailsByAadhaarDto>>> GetFarmersDetailsByAadhaarAsync(long aadharNumber)
    {
        try
        {
            var encodedAadhar = AadhaarEncoder.Encode(aadharNumber);

            var response = await http.GetAsync($"api/farmer-details-by-aadhaar/from-horti?AadharNumber={Uri.EscapeDataString(encodedAadhar)}");
            return await ApiResultHelper.ReadResultAsync<List<FarmerDetailsByAadhaarDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<FarmerDetailsByAadhaarDto>>.Failure($"Failed to fetch farmer details from horti: {ex.Message}");
        }
    }
    public async Task<Result<List<FarmerDetailsFromAgriSocietyByAadhaarDto>>> GetFarmersDetailsFromAgriSocietyByAadhaarAsync(long aadharNumber)
    {
        try
        {
            var encodedAadhar = AadhaarEncoder.Encode(aadharNumber);    

            var response = await http.GetAsync($"api/farmer-details-by-aadhaar/from-agri-society?AadharNumber={Uri.EscapeDataString(encodedAadhar)}");
            return await ApiResultHelper.ReadResultAsync<List<FarmerDetailsFromAgriSocietyByAadhaarDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<FarmerDetailsFromAgriSocietyByAadhaarDto>>.Failure($"Failed to fetch farmer details from agri society:  {ex.Message}");
        }
    }
}
