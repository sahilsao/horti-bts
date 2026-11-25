
using HortiBts.Api.Services.Soil;
using HortiBts.Shared.Common;
using HortiBts.Shared.Models.Soil;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Soil;

[Route("api/[controller]")]
[ApiController]
public sealed class SoilDetailsController(ISoilDetailsService service) : ControllerBase
{
    // Existing: ownership / land details
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string villageCode,
        [FromQuery] string khasraNo,
        CancellationToken ct)
    {
        var result = await service.GetAsync(villageCode, khasraNo, ct);
        return result.IsSuccess ? Ok(result) : StatusCode(502, result);
    }

    // New: bulk crop details
    [HttpPost("bulk")]
    public async Task<IActionResult> GetBulk(
        [FromBody] List<GirdawariSearchParam> parameters,
        CancellationToken ct)
    {
        if (parameters is null || parameters.Count == 0)
        {
            return BadRequest(
                Result<List<SoilDetailsDto>>.Failure(
                    "At least one Khasra record is required."));
        }

        var result = await service.GetMultipleAsync(parameters, ct);

        return result.IsSuccess
            ? Ok(result)
            : StatusCode(502, result);
    }
}
