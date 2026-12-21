using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.ApiKeys.Commands.UpdateStatus;

public class UpdateStatusApiKeyCommandValidator : AbstractValidator<UpdateStatusApiKeyCommand>
{
    public UpdateStatusApiKeyCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));
    }
}