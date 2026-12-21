namespace TestAPI.Business.Features.Auth.Commands.ResetPassword;

public class ResetPasswordResponse
{
    /// <summary>
    /// A user-facing message confirming that the password has been successfully reset.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}