
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Ufp;
using System.Net.Http.Json;

namespace HortiBts.Client.Services.Ufp;

public sealed class UfpApiService(HttpClient http)
{
    public async Task<Result<List<UfpFarmerDetailsByAadhaarDto>>> GetFarmerDataByAadhaarAsync(string aadhaarNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(aadhaarNumber))
            return Result<List<UfpFarmerDetailsByAadhaarDto>>.Failure("Aadhaar number is required.");

        var encodedAadhar = AadhaarEncoder.Encode(long.Parse(aadhaarNumber));

        using var response = await http.PostAsJsonAsync("api/ufp/farmer-details-by-aadhaar", new UfpAadhaarRequestDto
        {
            AadhaarNo = Uri.EscapeDataString(encodedAadhar)
        }, ct);

        return await ApiResultHelper.ReadResultAsync<List<UfpFarmerDetailsByAadhaarDto>>(response);
    }
}