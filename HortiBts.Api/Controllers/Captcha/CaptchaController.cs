using HortiBts.Shared.Common;
using HortiBts.Shared.Dtos.Captcha;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiBts.Api.Controllers.Captcha
{
    [Route("api/captcha")]
    [ApiController]
    [AllowAnonymous]
    public sealed class CaptchaController(ICaptchaService captcha) : ControllerBase
    {
        [HttpGet]
        [ResponseCache(NoStore = true)]
        public IActionResult Get()
        {
            var (id, image) = captcha.Create();
            return Ok(Result<CaptchaDto>.Success(new CaptchaDto(id, image)));
        }
    }
}
