using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.ApplicationVerification.NewFarmersApplication;
using System.Net.Http.Json;

namespace HortiBts.Client.Services.ApplicationVerification.NewApplication;

public class ApproveRejectrOldFarmerApplicationByDDHApiService(HttpClient http)
{
    public async Task<Result<int>> ApproveRejectOldFarmerApplicationByDDHAsync(int applicationId, int status, string remark)
    {
        try
        {
            var request = new ApproveRejectNewFarmerApplicationRequestDto
            {
                ApplicationId = applicationId,
                Status = status,
                Remark = remark
            };

            var response = await http.PostAsJsonAsync("api/old-application-verification/approve-reject-by-ddh", request);
            return await ApiResultHelper.ReadResultAsync<int>(response);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Failed to approve or reject farmer application: {ex.Message}");
        }
    }
}
