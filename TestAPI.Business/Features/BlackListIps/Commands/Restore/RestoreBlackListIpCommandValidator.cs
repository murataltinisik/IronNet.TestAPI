using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.BlackListIps.Commands.Restore;

public class RestoreBlackListIpCommandValidator : AbstractValidator<RestoreBlackListIpCommand>
{
    public RestoreBlackListIpCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));
    }
}