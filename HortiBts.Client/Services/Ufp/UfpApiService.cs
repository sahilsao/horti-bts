
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Ufp;
using System.Net.Http.Json;

namespace HortiBts.Client.Services.Ufp;

public sealed class UfpApiService(HttpClient http)
{
    public async Task<Result<List<UfpFarmerDto>>> GetFarmerDataByAadhaarAsync(string aadhaarNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(aadhaarNumber))
            return Result<List<UfpFarmerDto>>.Failure("Aadhaar number is required.");

        using var response = await http.PostAsJsonAsync("api/ufp/farmer-details-by-aadhaar", new UfpAadhaarRequestDto
        {
            AadhaarNo = aadhaarNumber
        }, ct);

        return await ApiResultHelper.ReadResultAsync<List<UfpFarmerDto>>(response);
    }
}