using Microsoft.AspNetCore.Mvc;
using HortiBts.Api.Services.Ufp;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Ufp;

namespace HortiBts.Api.Controllers.Ufp;

[Route("api/ufp")]
[ApiController]
public sealed class UfpController(IUfpService ufpService) : ControllerBase
{
    [HttpPost("farmer-details-by-aadhaar")]
    [EndpointSummary("Get farmer details by Aadhaar")]
    [EndpointDescription("Fetches farmer details from the UFP API using Aadhaar number.")]
    public async Task<IActionResult> GetFarmerDataByAadhaar([FromBody] FarmerAadhaarRequest request, CancellationToken ct)
    {
        if (!AadhaarEncoder.TryDecode(request.AadhaarNo, out var aadhaar))
            return BadRequest("Invalid Aadhaar number.");

        if (string.IsNullOrWhiteSpace(request.AadhaarNo))
        {
            return BadRequest(Result<List<UfpFarmerDetailsByAadhaarDto>>.Failure("Aadhaar number is required."));
        }

        var result = await ufpService.GetFarmerDataByAadhaarAsync(aadhaar.ToString(), ct);

        if (result.IsSuccess)
            return Ok(result);

        return StatusCode(StatusCodes.Status502BadGateway, result);
    }
}

public record FarmerAadhaarRequest(string AadhaarNo);
