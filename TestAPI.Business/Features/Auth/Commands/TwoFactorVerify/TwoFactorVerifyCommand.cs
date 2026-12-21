using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.TwoFactorVerify;

[AllowAnonymousRequest]
[CacheRemove("LoginHistories", true)]
public class TwoFactorVerifyCommand : ICommand<TwoFactorVerifyResponse>
{
    // The user's ID returned from the login step alongside RequiresTwoFactor = true.
    public Guid UserId { get; set; }

    // The 6-digit code sent to the user's email after the initial login attempt.
    public string Code { get; set; } = string.Empty;
}