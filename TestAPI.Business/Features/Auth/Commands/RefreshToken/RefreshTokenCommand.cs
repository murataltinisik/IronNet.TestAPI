using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.RefreshToken;

[AllowAnonymousRequest]
public class RefreshTokenCommand : ICommand<RefreshTokenResponse>
{
    public string RefreshToken { get; set; } = string.Empty;
}