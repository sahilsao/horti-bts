using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Crop;

namespace HortiBts.Client.Services.Crop
{
    public class CropApiService(HttpClient http)
    {
        public async Task<Result<List<CropCategoriesDto>>> GetCropCategoriesAsync()
        {
            try
            {
                var response = await http.GetAsync("api/crop/crop-categories");
                return await ApiResultHelper.ReadResultAsync<List<CropCategoriesDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<CropCategoriesDto>>.Failure($"Failed to fetch crop categories: {ex.Message}");
            }
        }

        public async Task<Result<List<CropCategoriesDto>>> GetCropCategoriesByTypeAsync(int Type)
        {
            try
            {
                var response = await http.GetAsync($"api/crop/crop-categories-by-type?type={Type}");
                return await ApiResultHelper.ReadResultAsync<List<CropCategoriesDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<CropCategoriesDto>>.Failure($"Failed to fetch crop categories: {ex.Message}");
            }
        }

         public async Task<Result<List<CropDto>>> GetCropsByCropCategoryIdAsync(int CropCategoryId)
        {
            try
            {
                var response = await http.GetAsync($"api/crop/crops-by-cropcategoryid?cropCategoryId={CropCategoryId}");
                return await ApiResultHelper.ReadResultAsync<List<CropDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<CropDto>>.Failure($"Failed to fetch crops: {ex.Message}");
            }
        }
    }
}
