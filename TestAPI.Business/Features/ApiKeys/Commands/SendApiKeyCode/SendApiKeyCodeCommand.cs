using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.ApiKeys.Commands.SendApiKeyCode;

// Signed-in users only: the code goes to the caller's own e-mail.
public class SendApiKeyCodeCommand : ICommand<SendApiKeyCodeResponse>;