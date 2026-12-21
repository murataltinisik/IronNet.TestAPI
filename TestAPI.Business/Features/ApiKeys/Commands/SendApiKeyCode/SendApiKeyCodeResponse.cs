namespace TestAPI.Business.Features.ApiKeys.Commands.SendApiKeyCode;

public class SendApiKeyCodeResponse
{
    // Localized message confirming the verification code was sent to the user's email.
    public string Message { get; set; } = string.Empty;
}