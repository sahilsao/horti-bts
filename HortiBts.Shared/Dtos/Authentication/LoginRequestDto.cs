using HortiBts.Shared.Enums.Authentication;

namespace HortiBts.Shared.Dtos.Authentication
{
    public class LoginRequestDto
    {
        public LoginType LoginType { get; set; }

        public string UserId { get; set; } = "";

        public string Password { get; set; } = "";
        public string CaptchaId { get; set; } = "";

        public string CaptchaInput { get; set; } = "";
        public bool ForceLogin { get; set; }
        public bool ForceLogout { get; init; } = false;
    }
}