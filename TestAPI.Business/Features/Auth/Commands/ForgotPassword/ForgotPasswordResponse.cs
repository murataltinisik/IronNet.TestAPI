namespace TestAPI.Business.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordResponse
{
    /// <summary>
    /// A user-facing message confirming that if the email exists,
    /// a verification code has been sent.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}