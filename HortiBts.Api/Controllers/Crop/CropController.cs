using HortiBts.Api.Repositories.Crop;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Crop
{
    [Route("api/crop")]
    [ApiController]
    [AllowAnonymous]
    public class CropController(CropRepository CropRepository) : ControllerBase
    {
        [HttpGet("crop-categories")]
        [EndpointSummary("Get all crop categories")]
        [EndpointDescription("Retrieves the list of all crop categories.")]
        public async Task<IActionResult> GetCropCategories()
        {

            var result = await CropRepository.GetCropCategoriesAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("crop-categories-by-type")]
        [EndpointSummary("Get crop categories by type")]
        [EndpointDescription("Retrieves the list of crop categories for a given type.")]
        public async Task<IActionResult> GetCropCategoriesByType([FromQuery] int type)
        {

            var result = await CropRepository.GetCropCategoriesByTypeAsync(type);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("crops-by-cropcategoryid")]
        [EndpointSummary("Get crops by crop category ID")]
        [EndpointDescription("Retrieves the list of crops for a given crop category ID.")]
        public async Task<IActionResult> GetCropsByCropCategoryId([FromQuery] int cropCategoryId)
        {

            var result = await CropRepository.GetCropByCropCategoryIdAsync(cropCategoryId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
