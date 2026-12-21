using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserSessions.Commands.RemoteLogout;

public class RemoteLogoutSessionCommandValidator : AbstractValidator<RemoteLogoutSessionCommand>
{
    public RemoteLogoutSessionCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.HistoryId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.UserSessions.HistoryId.Required"))
            .Must(id => Guid.TryParse(id.ToString(), out var guid) && guid != Guid.Empty)
            .WithMessage(localizationService.Translate("Validations.UserSessions.HistoryId.InvalidFormat"));
    }
}