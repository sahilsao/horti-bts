using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Dashboard.RHEO;
namespace HortiBts.Client.Services.Dashboard.RHEO;

public class RHEODashboardApiService(HttpClient http)
{
    public async Task<Result<List<ApplicationRegistrationTrendDto>>> GetApplicationRegistrationTrendAsync(
        int financialYear,
        int? districtCode = null,
        int? subDistrictCode = null,
        int? officerCode = null,
        int? villageCode = null)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/dashboard/rheo/application-registration-trend?" +
                $"&financialYear={financialYear}" +
                $"&districtCode={districtCode}" +
                $"&subDistrictCode={subDistrictCode}" +
                $"&officerCode={officerCode}" +
                $"&villageCode={villageCode}"
            );
            return await ApiResultHelper.ReadResultAsync<List<ApplicationRegistrationTrendDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationRegistrationTrendDto>>.Failure($"Failed to fetch application registration trend: {ex.Message}");
        }
    }

    public async Task<Result<List<ApplicationStatusDto>>> GetApplicationRegistrationStatusAsync(
        int financialYear,
        int? districtCode = null,
        int? subDistrictCode = null,
        int? officerCode = null,
        int? villageCode = null)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/dashboard/rheo/application-registration-status?" +
                $"&financialYear={financialYear}" +
                $"&districtCode={districtCode}" +
                $"&subDistrictCode={subDistrictCode}" +
                $"&officerCode={officerCode}" +
                $"&villageCode={villageCode}"
            );
            return await ApiResultHelper.ReadResultAsync<List<ApplicationStatusDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationStatusDto>>.Failure($"Failed to fetch registration status: {ex.Message}");
        }
    }

    public async Task<Result<List<ApplicationCategoryDto>>> GetApplicationCategoryCountAsync(
        int financialYear,
        int? districtCode = null,
        int? subDistrictCode = null,
        int? officerCode = null,
        int? villageCode = null)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/dashboard/rheo/application-category-count?" +
                $"&financialYear={financialYear}" +
                $"&districtCode={districtCode}" +
                $"&subDistrictCode={subDistrictCode}" +
                $"&officerCode={officerCode}" +
                $"&villageCode={villageCode}"
            );
            return await ApiResultHelper.ReadResultAsync<List<ApplicationCategoryDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationCategoryDto>>.Failure($"Failed to fetch category count: {ex.Message}");
        }
    }

    public async Task<Result<List<ApplicationSchemeDto>>> GetApplicationSchemeCountAsync(
        int financialYear,
        int? districtCode = null,
        int? subDistrictCode = null,
        int? officerCode = null,
        int? villageCode = null)
    {
        try
        {
            var response = await http.GetAsync(
                $"api/dashboard/rheo/application-scheme-count?" +
                $"&financialYear={financialYear}" +
                $"&districtCode={districtCode}" +
                $"&subDistrictCode={subDistrictCode}" +
                $"&officerCode={officerCode}" +
                $"&villageCode={villageCode}"
            );
            return await ApiResultHelper.ReadResultAsync<List<ApplicationSchemeDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<ApplicationSchemeDto>>.Failure($"Failed to fetch scheme count: {ex.Message}");
        }
    }

    public async Task<Result<List<RecentApplicationDto>>> GetRecentApplicationsAsync(
    int financialYear,
    int? districtCode = null,
    int? subDistrictCode = null,
    int? officerCode = null,
    int? villageCode = null)
    {
        try
        {
            var response = await http.GetAsync(
                   $"api/dashboard/rheo/recent-applications?" +
                   $"&financialYear={financialYear}" +
                   $"&districtCode={districtCode}" +
                   $"&subDistrictCode={subDistrictCode}" +
                   $"&officerCode={officerCode}" +
                   $"&villageCode={villageCode}"
            );
            return await ApiResultHelper.ReadResultAsync<List<RecentApplicationDto>>(response);
        }
        catch (Exception ex)
        {
            return Result<List<RecentApplicationDto>>.Failure($"Failed to fetch recent applications: {ex.Message}");
        }
    }
}

