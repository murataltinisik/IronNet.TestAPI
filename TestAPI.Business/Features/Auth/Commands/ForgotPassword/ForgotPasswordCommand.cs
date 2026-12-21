using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.ForgotPassword;

/// <summary>
/// Command that initiates the password reset flow for a user.
/// Generates a one-time verification code and sends it to the user's registered email address.
/// </summary>
/// <param name="Email">The email address associated with the account requesting a password reset.</param>
[AllowAnonymousRequest]
public record ForgotPasswordCommand(string Email) : ICommand<ForgotPasswordResponse>;