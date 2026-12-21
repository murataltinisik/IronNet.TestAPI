namespace TestAPI.Business.Features.Auth.Commands.TwoFactorVerify;

public class TwoFactorVerifyResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}