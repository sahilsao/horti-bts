using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Soil;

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
                $"api/soil-details?villageCode={Uri.EscapeDataString(villageCode)}&khasraNo={Uri.EscapeDataString(khasraNo)}",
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

    // Single Khasra
    public async Task<Result<List<SoilDetailsDto>>> GetCropDetailsAsync(
        string villageCode,
        string khasraNo,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/crop-details?villageCode={Uri.EscapeDataString(villageCode)}&khasraNo={Uri.EscapeDataString(khasraNo)}",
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
                $"Failed to fetch crop details: {ex.Message}");
        }
    }

    // Multiple Khasra
    public async Task<Result<List<SoilDetailsDto>>> GetCropDetailsBulkAsync(
        List<GirdawariSearchParam> parameters,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await http.PostAsJsonAsync(
                "api/crop-details-bulk",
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
                $"Failed to fetch crop details: {ex.Message}");
        }
    }
}
