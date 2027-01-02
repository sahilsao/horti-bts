using HortiBts.Api.Repositories.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Categories
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController(CategoriesRepository CategoriesRepository) : ControllerBase
    {
        [HttpGet("all-categories")]
        [EndpointSummary("Get all categories")]
        [EndpointDescription("Retrieves the list of all categories.")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategories()
        {

            var result = await CategoriesRepository.GetCategoriesAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("subcategories-by-castecode")]
        [EndpointSummary("Get sub categories")]
        [EndpointDescription("Retrieves the list of sub categories for caste code.")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSubCategories([FromQuery] int casteCode)
        {
            var result = await CategoriesRepository.GetSubCategoriesAsync(casteCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
