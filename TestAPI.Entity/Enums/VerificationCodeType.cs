namespace TestAPI.Entity.Enums;

/// <summary>
/// Defines the purpose for which a verification code was issued.
/// </summary>
public enum VerificationCodeType
{
    /// <summary>
    /// Issued when the user requests to change their email address.
    /// The code must be verified before the new email is applied.
    /// </summary>
    EmailChange = 0,

    /// <summary>
    /// Issued when the user initiates a password reset flow.
    /// </summary>
    ForgotPassword = 1,

    /// <summary>
    /// Issued after registration to confirm ownership of the provided email address.
    /// </summary>
    EmailVerification = 2,

    /// <summary>
    /// Issued as a second factor during login when two-factor authentication is enabled.
    /// </summary>
    TwoFactorAuthentication = 3,

    /// <summary>
    /// Issued when the user requests to view or regenerate their API key.
    /// Ensures sensitive key material is only exposed after explicit user confirmation.
    /// </summary>
    ApiKeyAccess = 4,
}