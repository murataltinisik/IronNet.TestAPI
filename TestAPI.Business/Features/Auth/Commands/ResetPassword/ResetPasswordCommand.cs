using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.ResetPassword;

/// <summary>
/// Command that completes the password reset flow.
/// Validates the one-time code issued during the forgot-password step,
/// then replaces the user's current password with the new one provided.
/// </summary>
/// <param name="Email">The email address of the account whose password is being reset.</param>
/// <param name="Code">The one-time verification code sent to the user's email.</param>
/// <param name="NewPassword">The new password to set for the account.</param>
/// <param name="NewPasswordConfirm">Must match <paramref name="NewPassword"/> exactly.</param>
[AllowAnonymousRequest]
public record ResetPasswordCommand(
    string Email,
    string Code,
    string NewPassword,
    string NewPasswordConfirm
) : ICommand<ResetPasswordResponse>;