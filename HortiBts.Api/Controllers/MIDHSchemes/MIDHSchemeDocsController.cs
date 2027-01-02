using HortiBts.Api.Repositories.MIDHSchemes;
using HortiBts.Shared.Dtos.MIDHSchemes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.MIDHSchemes;

[Route("api/midh-schemes")]
[ApiController]
[AllowAnonymous]
public class MIDHSchemeDocsController(MIDHSchemeDocRepository repository) : ControllerBase
{
    // GET api/midh-schemes/{schemeId}/documents
    [HttpGet("{schemeId}/documents")]
    [EndpointSummary("Get midh scheme documents")]
    [EndpointDescription("Retrieves the midh documents associated with a specific scheme.")]
    public async Task<ActionResult<IEnumerable<MIDHSchemeDocDto>>> GetByMidhSchemeId(int schemeId, [FromQuery] string? docType)
    {

        var docs = await repository.GetByMidhSchemeIdAsync(schemeId);
        return Ok(docs);

    }
}