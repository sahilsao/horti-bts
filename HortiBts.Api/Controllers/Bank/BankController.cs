using HortiBts.Api.Repositories.Bank;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Bank
{
    [Route("api/bank")]
    [ApiController]
    public class BankController(BankRepository bankRepository) : ControllerBase
    {
        [HttpGet("all")]
        [EndpointSummary("Get all banks")]
        [EndpointDescription("Retrieves the list of all banks available in the system.")]
        public async Task<IActionResult> GetAllBanks()
        {

            var result = await bankRepository.GetAllBanksAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("banks-from-state")]
        [EndpointSummary("Get all banks from state")]
        [EndpointDescription("Retrieves the list of all banks from state available in the system.")]
        public async Task<IActionResult> GetAllBanksFromState()
        {

            var result = await bankRepository.GetAllBanksFromStateAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("banks-from-district-code")]
        [EndpointSummary("Get all bank from district code")]
        [EndpointDescription("Retrieves the list of all bank from district code available in the system.")]
        public async Task<IActionResult> GetBanksFromDistrictCode([FromQuery] int districtCode)
        {

            var result = await bankRepository.GetBanksByDistrictCodeAsync(districtCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("bank-branches-from-state-by-bank-code")]
        [EndpointSummary("Get all bank branches from state by bank code")]
        [EndpointDescription("Retrieves the list of all bank branches from bank code available in the system.")]
        public async Task<IActionResult> GetBankBranchesFromStateByBankCode([FromQuery] int bankCode)
        {

            var result = await bankRepository.GetAllBankBranchesFromStateByBankCodeAsync(bankCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }

        [HttpGet("bank-branches-from-district-code-and-bank-code")]
        [EndpointSummary("Get all bank branches from district code and bank code")]
        [EndpointDescription("Retrieves the list of all bank branches from district code and bank code available in the system.")]
        public async Task<IActionResult> GetBankBranchesByDistrictCodeAndBankCode([FromQuery] int districtCode, [FromQuery] int bankCode)
        {

            var result = await bankRepository.GetBankBranchesByDistrictCodeAndBankCodeAsync(districtCode, bankCode);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result);

        }
    }
}
