
using System.Net.Http.Json;
using HortiBts.Shared.Common;
using HortiBts.Shared.Models.Soil;

namespace HortiBts.Client.Services.Soil;

public class SoilDetailsApiService(HttpClient http)
{
    // Single Khasra
    public async Task<Result<List<SoilDetailsDto>>> GetSoilDetailsAsync(
        string villageCode,
        string khasraNo,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/soildetails?villageCode={Uri.EscapeDataString(villageCode)}&khasraNo={Uri.EscapeDataString(khasraNo)}",
                cancellationToken);

            return await ApiResultHelper.ReadResultAsync<List<SoilDetailsDto>>(response);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<List<SoilDetailsDto>>.Failure(
                $"Failed to fetch soil details: {ex.Message}");
        }
    }

    // Multiple Khasra
    public async Task<Result<List<SoilDetailsDto>>> GetSoilDetailsBulkAsync(
        List<GirdawariSearchParam> parameters,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await http.PostAsJsonAsync(
                "api/soildetails/bulk",
                parameters,
                cancellationToken);

            return await ApiResultHelper.ReadResultAsync<List<SoilDetailsDto>>(response);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Result<List<SoilDetailsDto>>.Failure(
                $"Failed to fetch soil details: {ex.Message}");
        }
    }
}
