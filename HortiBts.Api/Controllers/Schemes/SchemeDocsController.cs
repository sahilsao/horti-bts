using HortiBts.Api.Repositories.Schemes;
using HortiBts.Shared.Dtos.Schemes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Schemes;

[Route("api/schemes")]
[ApiController]
[AllowAnonymous]
public class SchemeDocsController(SchemeDocRepository repository) : ControllerBase
{
    // GET api/schemes/136/documents?docType=SCHEME_NEW
    // docType is accepted for parity with the original contract but currently unused.
    [HttpGet("{schemeId}/documents")]
    [EndpointSummary("Get scheme documents")]
    [EndpointDescription("Retrieves the documents associated with a specific scheme. An optional document type can be provided to maintain compatibility with the existing API contract.")]
    public async Task<ActionResult<IEnumerable<SchemeDocDto>>> GetBySchemeId(int schemeId, [FromQuery] string? docType)
    {

        var docs = await repository.GetBySchemeIdAsync(schemeId);
        return Ok(docs);

    }
}