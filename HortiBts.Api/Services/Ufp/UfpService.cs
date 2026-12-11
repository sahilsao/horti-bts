
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Ufp;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace HortiBts.Api.Services.Ufp;

public interface IUfpService
{
    Task<Result<List<UfpFarmerDetailsByAadhaarDto>>> GetFarmerDataByAadhaarAsync(string aadhaarNumber, CancellationToken ct);
}

public sealed class UfpService(HttpClient http, ILogger<UfpService> logger) : IUfpService
{
    private const string UfpRootUrl = "https://kisan.cg.nic.in/deptApi25/outer/";

    private const string Username = "AgriDept";
    private const string Password = "AgriDept@2024";

    private const string Endpoint = "post/getFarmerDetailsByAadhar";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<Result<List<UfpFarmerDetailsByAadhaarDto>>> GetFarmerDataByAadhaarAsync(string aadhaarNumber, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(aadhaarNumber))
            {
                return Result<List<UfpFarmerDetailsByAadhaarDto>>.Failure("Aadhaar number is required.");
            }

            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Username}:{Password}"));

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{UfpRootUrl}{Endpoint}");

            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            request.Content = JsonContent.Create(new
            {
                aadhar_no = aadhaarNumber
            });

            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);

            var body = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogError("UFP New API returned {StatusCode}", (int)response.StatusCode);

                return Result<List<UfpFarmerDetailsByAadhaarDto>>.Failure($"UFP service returned {(int)response.StatusCode}.");
            }

            var result =
                JsonSerializer.Deserialize<UfpFarmerResponseDto>(body, JsonOptions);

            if (result is null)
            {
                return Result<List<UfpFarmerDetailsByAadhaarDto>>.Failure("UFP service returned an invalid response.");
            }

            if (!string.IsNullOrWhiteSpace(result.Error))
            {
                return Result<List<UfpFarmerDetailsByAadhaarDto>>.Failure(result.Error);
            }

            return Result<List<UfpFarmerDetailsByAadhaarDto>>.Success(result.Data ?? []);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "UFP farmer lookup failed.");

            return Result<List<UfpFarmerDetailsByAadhaarDto>>.Failure("UFP farmer lookup failed.");
        }
    }
}
