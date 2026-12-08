using HortiBts.Api.Repositories.Categories;
using HortiBts.Api.Repositories.Crop;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Crop
{
    [Route("api/crop")]
    [ApiController]
    public class CropController(ICropRepository CropRepository, ILogger<CropController> logger) : ControllerBase
    {
        [HttpGet("crop-categories")]
        [EndpointSummary("Get all crop categories")]
        [EndpointDescription("Retrieves the list of all crop categories available in the system.")]
        public async Task<IActionResult> GetCropCategories()
        {
            try
            {
                var result = await CropRepository.GetCropCategoriesAsync();

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load crop categories.");
                return Problem(detail: "Failed to load crop categories.", statusCode: 500);
            }
        }

        [HttpGet("crop-categories-by-type")]
        [EndpointSummary("Get crop categories by type")]
        [EndpointDescription("Retrieves the list of crop categories for a given type.")]
        public async Task<IActionResult> GetCropCategoriesByType([FromQuery] int type)
        {
            try
            {
                var result = await CropRepository.GetCropCategoriesByTypeAsync(type);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load crop categories.");
                return Problem(detail: "Failed to load crop categories.", statusCode: 500);
            }
        }

        [HttpGet("crops-by-cropcategoryid")]
        [EndpointSummary("Get crops by crop category ID")]
        [EndpointDescription("Retrieves the list of crops for a given crop category ID.")]
        public async Task<IActionResult> GetCropsByCropCategoryId([FromQuery] int cropCategoryId)
        {
            try
            {
                var result = await CropRepository.GetCropByCropCategoryIdAsync(cropCategoryId);

                if (!result.IsSuccess)
                    return Problem(detail: result.Error, statusCode: 500);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to load crops.");
                return Problem(detail: "Failed to load crops.", statusCode: 500);
            }
        }        
    }
}
