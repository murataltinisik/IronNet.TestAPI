using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.Login;

[AllowAnonymousRequest]
[CacheRemove("LoginHistories", true)]
public class LoginCommand : ICommand<LoginResponse>
{
    public string? Password { get; set; }
    public string? UniqueValue { get; set; }
}