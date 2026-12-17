using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Categories;

namespace HortiBts.Client.Services.Categories
{
    public class CategoriesApiService(HttpClient http)
    {
        public async Task<Result<List<CategoriesDto>>> GetCategoriesAsync()
        {
            try
            {
                var response = await http.GetAsync("api/categories/all-categories");
                return await ApiResultHelper.ReadResultAsync<List<CategoriesDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<CategoriesDto>>.Failure($"Failed to fetch categories: {ex.Message}");
            }
        }

        public async Task<Result<List<SubCategoriesDto>>> GetSubCategoriesAsync(int casteCode)
        {
            try
            {
                var response = await http.GetAsync($"api/categories/subcategories-by-castecode?casteCode={casteCode}");
                return await ApiResultHelper.ReadResultAsync<List<SubCategoriesDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<SubCategoriesDto>>.Failure($"Failed to fetch subcategories: {ex.Message}");
            }
        }
    }
}
