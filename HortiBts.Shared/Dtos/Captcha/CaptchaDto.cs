using System;

namespace HortiBts.Shared.Dtos.Captcha;

public sealed record CaptchaDto(string Id, string Image);   // Image is a data: URI