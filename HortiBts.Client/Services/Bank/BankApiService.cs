using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Bank;

namespace HortiBts.Client.Services.Bank
{

    public class BankApiService(HttpClient http)
    {
        public async Task<Result<List<BankDto>>> GetAllBanksAsync()
        {
            try
            {
                var response = await http.GetAsync($"api/bank/all");
                return await ApiResultHelper.ReadResultAsync<List<BankDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<BankDto>>.Failure($"Failed to fetch all banks: {ex.Message}");
            }
        }

        public async Task<Result<List<BankDto>>> GetBanksFromStateAsync()
        {
            try
            {
                var response = await http.GetAsync($"api/bank/banks-from-state");
                return await ApiResultHelper.ReadResultAsync<List<BankDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<BankDto>>.Failure($"Failed to fetch banks from state: {ex.Message}");
            }
        }

        public async Task<Result<List<BankDto>>> GetBanksFromDistrictCodeAsync(int districtCode)
        {
            try
            {
                var response = await http.GetAsync($"api/bank/banks-from-district-code?districtCode={districtCode}");
                return await ApiResultHelper.ReadResultAsync<List<BankDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<BankDto>>.Failure($"Failed to fetch banks from district code: {ex.Message}");
            }
        }

        public async Task<Result<List<BankBranchDto>>> GetBankBranchesFromStateByBankCodeAsync(int bankCode)
        {
            try
            {
                var response = await http.GetAsync($"api/bank/bank-branches-from-state-by-bank-code?bankCode={bankCode}");
                return await ApiResultHelper.ReadResultAsync<List<BankBranchDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<BankBranchDto>>.Failure($"Failed to fetch bank branches from bank code: {ex.Message}");
            }
        }

        public async Task<Result<List<BankBranchDto>>> GetBankBranchesByDistrictCodeAndBankCodeAsync(int districtCode, int bankCode)
        {
            try
            {
                var response = await http.GetAsync($"api/bank/bank-branches-from-district-code-and-bank-code?districtCode={districtCode}&bankCode={bankCode}");
                return await ApiResultHelper.ReadResultAsync<List<BankBranchDto>>(response);
            }
            catch (Exception ex)
            {
                return Result<List<BankBranchDto>>.Failure($"Failed to fetch bank branches from district code and bank code: {ex.Message}");
            }
        }
    }
}
