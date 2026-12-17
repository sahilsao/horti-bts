
using HortiBts.Api.Services.Soil;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Soil;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Soil;

[Route("api")]
[ApiController]
public sealed class SoilDetailsController(ISoilDetailsService service) : ControllerBase
{
    // Existing: ownership / land details
    [HttpGet("soil-details")]
    public async Task<IActionResult> GetSoilDetails(
        [FromQuery] string villageCode,
        [FromQuery] string khasraNo,
        CancellationToken ct)
    {
        var result = await service.GetSoilDetailsAsync(villageCode, khasraNo, ct);
        return result.IsSuccess ? Ok(result) : StatusCode(502, result);
    }

    // New: crop details
    [HttpGet("crop-details")]
    public async Task<IActionResult> GetCrop(
        [FromQuery] string villageCode,
        [FromQuery] string khasraNo,
        CancellationToken ct)
    {
        var result = await service.GetCropDetailsAsync(villageCode, khasraNo, ct);
        return result.IsSuccess ? Ok(result) : StatusCode(502, result);
    }

    // New: bulk crop details
    [HttpPost("crop-details-bulk")]
    public async Task<IActionResult> GetCropDetailsBulk(
        [FromBody] List<GirdawariSearchParam> parameters,
        CancellationToken ct)
    {
        if (parameters is null || parameters.Count == 0)
        {
            return BadRequest(
                Result<List<SoilDetailsDto>>.Failure(
                    "At least one Khasra record is required."));
        }

        var result = await service.GetMultipleCropDetailsAsync(parameters, ct);

        return result.IsSuccess
            ? Ok(result)
            : StatusCode(502, result);
    }
}
