using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.ApiKeys.Commands.Regenerate;

public class RegenerateApiKeyCommandValidator : AbstractValidator<RegenerateApiKeyCommand>
{
    public RegenerateApiKeyCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));

        // Verification code is required and must be exactly 8 characters.
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.VerificationCode.Required"))
            .Length(8)
            .WithMessage(localizationService.Translate("Validations.Common.VerificationCode.InvalidLength", 8));
    }
}