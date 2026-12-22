using System;
using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Captcha;

namespace HortiBts.Client.Services.Captcha;

public class CaptchaApiService(HttpClient http)
{
    public async Task<Result<CaptchaDto>> GetCaptchaAsync()
    {
        try { return await ApiResultHelper.ReadResultAsync<CaptchaDto>(await http.GetAsync("api/captcha")); }
        catch (Exception ex) { return Result<CaptchaDto>.Failure($"Captcha failed: {ex.Message}"); }
    }
}
