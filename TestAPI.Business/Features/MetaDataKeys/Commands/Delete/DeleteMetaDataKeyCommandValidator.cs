using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Delete;

public class DeleteMetaDataKeyCommandValidator : AbstractValidator<DeleteMetaDataKeyCommand>
{
    public DeleteMetaDataKeyCommandValidator(ILocalizationService localizationService)
    {
        // Id is required.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));
    }
}