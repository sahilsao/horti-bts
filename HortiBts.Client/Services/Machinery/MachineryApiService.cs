using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Machinery;

namespace HortiBts.Client.Services.Machinery
{
    public class MachineryApiService(HttpClient http)
    {
        public async Task<Result<List<MachineryDto>>> GetAllMachineryAsync()
        {
            try
            {
                var response = await http.GetAsync("api/machinery/all-machinery");
                return await ApiResultHelper.ReadResultAsync<List<MachineryDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<MachineryDto>>.Failure($"Failed to fetch machinery: {ex.Message}");
            }
        }

        public async Task<Result<List<MachineryCategoryDto>>> GetMachineryCategoryByItemCodeAsync(int itemCode)
        {
            try
            {
                var response = await http.GetAsync($"api/machinery/machinery-category?itemCode={itemCode}");
                return await ApiResultHelper.ReadResultAsync<List<MachineryCategoryDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<MachineryCategoryDto>>.Failure($"Failed to fetch machinery categories: {ex.Message}");
            }
        }

    }
}
