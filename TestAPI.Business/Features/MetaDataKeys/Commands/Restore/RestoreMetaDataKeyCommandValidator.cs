using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Restore;

public class RestoreMetaDataKeyCommandValidator : AbstractValidator<RestoreMetaDataKeyCommand>
{
    public RestoreMetaDataKeyCommandValidator(ILocalizationService localizationService)
    {
        // Id is required.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));
    }
}