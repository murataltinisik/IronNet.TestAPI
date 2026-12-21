namespace TestAPI.Business.Features.Users.Commands.ConfirmEmailChange;

public class ConfirmEmailChangeResponse
{
    // Localized message confirming the email address was successfully changed.
    public string Message { get; set; } = string.Empty;

    // The new email address that was applied to the account.
    public string NewEmail { get; set; } = string.Empty;
}