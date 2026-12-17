using HortiBts.Shared.Enums.Authentication;

namespace HortiBts.Api.Dtos.Authentication
{
    public class RefreshTokenRecord
    {
        public long Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public LoginType LoginType { get; set; }

        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedByIp { get; set; }

        public bool IsActive => DateTime.UtcNow < ExpiresAt;
    }
}
