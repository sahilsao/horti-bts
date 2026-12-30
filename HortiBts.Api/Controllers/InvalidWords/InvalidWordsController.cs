using HortiBts.Api.Repositories.InvalidWords;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.InvalidWords
{
    [Route("api/invalid-words")]
    [ApiController]
    public class InvalidWordsController(InvalidWordsRepository repository) : ControllerBase
    {
        [HttpGet("all")]
        [EndpointSummary("Get all invalid words")]
        [EndpointDescription("Retrieves the all invalid words.")]
        public async Task<IActionResult> GetForReport()
        {
            var result = await repository.GetInvalidWordsAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }

}
