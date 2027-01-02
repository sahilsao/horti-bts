using HortiBts.Api.Repositories.Notices;
using HortiBts.Shared.Dtos.Notices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HortiBts.Api.Controllers.Notices;

[Route("api/notices")]
[ApiController]
[AllowAnonymous]
public class NoticeDocsController(NoticeDocRepository repository) : ControllerBase
{
    [HttpGet("{noticeId}/documents")]
    [EndpointSummary("Get notice documents")]
    [EndpointDescription("Retrieves the documents associated with a specific notice. An optional document type can be provided to maintain compatibility with the existing API contract.")]
    public async Task<ActionResult<IEnumerable<NoticeDocDto>>> GetByNoticeId(int noticeId, [FromQuery] string? docType)
    {

        var docs = await repository.GetByNoticeIdAsync(noticeId);
        return Ok(docs);

    }
}