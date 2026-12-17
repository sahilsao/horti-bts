namespace HortiBts.Shared.Dtos.Authentication
{
    public record LoginResponseDto(
        string AccessToken,
        DateTime AccessTokenExpires,
        string RefreshToken,
        DateTime RefreshTokenExpires,

        string UserId,
        string Role,

        int UserType,

        string UsernameEn,
        string UsernameHi,

        string? DistrictCode,

        bool PasswordFlag,

        string? SubDistrictCode = null
    );
}
