using HortiBts.Api.Repositories.Categories;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Categories
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController(ICategoriesRepository CategoriesRepository, ILogger<CategoriesController> logger) : ControllerBase
    {
        [HttpGet("all-categories")]
        [EndpointSummary("Get all categories")]
        [EndpointDescription("Retrieves the list of all categories available in the system.")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var result = await CategoriesRepository.GetCategoriesAsync();

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load categories.");
                return Problem(detail: "Failed to load categories.", statusCode: 500);
            }
        }

        [HttpGet("subcategories-by-castecode")]
        [EndpointSummary("Get sub categories")]
        [EndpointDescription("Retrieves the list of sub categories for caste code available in the system.")]
        public async Task<IActionResult> GetSubCategories([FromQuery] int casteCode)
        {
            try
            {
                var result = await CategoriesRepository.GetSubCategoriesAsync(casteCode);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load sub categories.");
                return Problem(detail: "Failed to load sub categories.", statusCode: 500);
            }
        }
    }
}
