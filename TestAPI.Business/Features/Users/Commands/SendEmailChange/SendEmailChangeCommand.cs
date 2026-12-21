using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.SendEmailChange;

public class SendEmailChangeCommand : ICommand<SendEmailChangeResponse>
{
    public string NewEmail { get; set; } = string.Empty;
}