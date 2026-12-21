using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.BlackListIps.Commands.Delete;

public class DeleteBlackListIpCommandValidator : AbstractValidator<DeleteBlackListIpCommand>
{
    public DeleteBlackListIpCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));
    }
}