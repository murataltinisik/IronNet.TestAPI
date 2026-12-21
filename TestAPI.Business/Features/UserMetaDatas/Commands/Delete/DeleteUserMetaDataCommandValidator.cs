using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserMetaDatas.Commands.Delete;

public class DeleteUserMetaDataCommandValidator : AbstractValidator<DeleteUserMetaDataCommand>
{
    public DeleteUserMetaDataCommandValidator(ILocalizationService localizationService)
    {
        // Id is required.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));
    }
}