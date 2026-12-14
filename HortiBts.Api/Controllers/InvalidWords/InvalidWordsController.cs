using HortiBts.Api.Repositories.FinancialYears;
using HortiBts.Api.Repositories.InvalidWords;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.InvalidWords
{
    [Route("api/invalid-words")]
    [ApiController]
    public class InvalidWordsController(IInvalidWordsRepository repository, ILogger<InvalidWordsController> logger) : ControllerBase
    {
        [HttpGet("all")]
        [EndpointSummary("Get all invalid words")]
        [EndpointDescription("Retrieves the all invalid words.")]
        public async Task<IActionResult> GetForReport()
        {
            try
            {
                var result = await repository.GetInvalidWordsAsync();

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while retrieving invalid words.");
                return Problem(detail: "An unexpected error occurred.", statusCode: 500);
            }
        }        
    }

}
