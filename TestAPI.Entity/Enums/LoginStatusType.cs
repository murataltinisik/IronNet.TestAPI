namespace TestAPI.Entity.Enums;

public enum LoginStatusType
{
    // The user provided valid credentials and passed all account checks.
    Success = 0,

    // The username or email was found but the supplied password did not match.
    InvalidPassword = 1,

    // No account exists for the given username or email.
    UserNotFound = 2,

    // The account has been temporarily or permanently locked (e.g. too many failed attempts).
    AccountLocked = 3,

    // The account exists but has been deactivated by an administrator.
    AccountInactive = 4,
    
    // The two-factor authentication code was missing, invalid, or expired.
    InvalidTwoFactorCode = 5
}