using Dapper;
using HortiBts.Api.Data;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Bank;

namespace HortiBts.Api.Repositories.Bank
{
    public interface IBankRepository
    {
        
        Task<Result<List<BankDto>>> GetAllBanksAsync();
        Task<Result<List<BankDto>>> GetAllBanksFromStateAsync();
        Task<Result<List<BankDto>>> GetBanksByDistrictCodeAsync(int districtCode);
        Task<Result<List<BankBranchDto>>> GetAllBankBranchesFromStateByBankCodeAsync(int bankCode);
        Task<Result<List<BankBranchDto>>> GetBankBranchesByDistrictCodeAndBankCodeAsync(int districtCode, int bankCode);

        // all banks from mas_bank
    }

    public class BankRepository(IDbConnectionFactory dbFactory) : IBankRepository
    {
        public async Task<Result<List<BankDto>>> GetAllBanksAsync()
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                SELECT 
                    m.bank_code AS BankCode,
                    m.bank_name AS BankName
                FROM mas_bank m
                ORDER BY m.bank_name
                """;
                var result = await connection.QueryAsync<BankDto>(sql);
                return Result<List<BankDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<BankDto>>.Failure($"Failed to fetch all banks: {ex.Message}");
            }
        }
        public async Task<Result<List<BankDto>>> GetAllBanksFromStateAsync()
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                SELECT DISTINCT
                    m.bank_code AS BankCode,
                    m.bank_name AS BankName
                FROM mas_bankbranch m
                WHERE m.merge_flag IN ('O','F','N')
                ORDER BY m.bank_name
                """;
                var result = await connection.QueryAsync<BankDto>(sql);
                return Result<List<BankDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<BankDto>>.Failure($"Failed to fetch banks from district: {ex.Message}");
            }
        }

        public async Task<Result<List<BankDto>>> GetBanksByDistrictCodeAsync(int districtCode)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                SELECT DISTINCT
                    m.bank_code AS BankCode,
                    m.bank_name AS BankName
                FROM mas_bankbranch m
                WHERE m.district_code= @DistrictCode
                AND m.merge_flag IN ('O','F','N')
                ORDER BY m.bank_name
                """;
                var result = await connection.QueryAsync<BankDto>(sql, new { DistrictCode = districtCode });
                return Result<List<BankDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<BankDto>>.Failure($"Failed to fetch banks from district: {ex.Message}");
            }
        }

        public async Task<Result<List<BankBranchDto>>> GetAllBankBranchesFromStateByBankCodeAsync(int bankCode)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                SELECT 
                    *
                FROM mas_bankbranch
                WHERE bank_code= @BankCode
                AND merge_flag IN ('O','F','N')
                ORDER BY branch_name
                """;
                var result = await connection.QueryAsync<BankBranchDto>(sql, new { BankCode = bankCode });
                return Result<List<BankBranchDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<BankBranchDto>>.Failure($"Failed to fetch banks branches from district code and bank code: {ex.Message}");
            }
        }

        public async Task<Result<List<BankBranchDto>>> GetBankBranchesByDistrictCodeAndBankCodeAsync(int districtCode, int bankCode)
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Bts);
                const string sql = """
                SELECT 
                    *
                FROM mas_bankbranch
                WHERE bank_code= @BankCode
                AND district_code= @DistrictCode
                AND merge_flag IN ('O','F','N')
                ORDER BY branch_name
                """;
                var result = await connection.QueryAsync<BankBranchDto>(sql, new { DistrictCode = districtCode, BankCode = bankCode });
                return Result<List<BankBranchDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<BankBranchDto>>.Failure($"Failed to fetch banks branches from district code and bank code: {ex.Message}");
            }
        }
    }
}
