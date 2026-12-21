namespace TestAPI.Business.Features.Auth.Commands.Login;

public class LoginResponse
{
    public Guid UserId { get; set; }
    public bool RequiresTwoFactor { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}