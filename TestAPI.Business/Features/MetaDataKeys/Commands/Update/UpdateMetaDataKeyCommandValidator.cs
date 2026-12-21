using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Update;

public class UpdateMetaDataKeyCommandValidator : AbstractValidator<UpdateMetaDataKeyCommand>
{
    public UpdateMetaDataKeyCommandValidator(ILocalizationService localizationService)
    {
        // Id is required.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));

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