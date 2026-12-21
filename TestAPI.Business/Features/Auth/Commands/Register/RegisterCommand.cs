using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.Register;

[AllowAnonymousRequest]
[CacheRemove("LoginHistories", true)]
public class RegisterCommand : ICommand<RegisterResponse>
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [SensitiveData]
    public string Password { get; set; } = string.Empty;
}