using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Create;

public class CreateMetaDataKeyCommandValidator : AbstractValidator<CreateMetaDataKeyCommand>
{
    public CreateMetaDataKeyCommandValidator(ILocalizationService localizationService)
    {
        // Key is required and must not exceed 100 characters.
        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.MetaDataKey.Key.Required"))
            .MaximumLength(100)
            .WithMessage(localizationService.Translate("Validations.MetaDataKey.Key.MaxLength"));

        // Description is required and must not exceed 250 characters.
        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.MetaDataKey.Description.Required"))
            .MaximumLength(250)
            .WithMessage(localizationService.Translate("Validations.MetaDataKey.Description.MaxLength"));
    }
}