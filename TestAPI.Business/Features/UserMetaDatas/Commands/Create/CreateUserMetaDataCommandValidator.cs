using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserMetaDatas.Commands.Create;

public class CreateUserMetaDataCommandValidator : AbstractValidator<CreateUserMetaDataCommand>
{
    public CreateUserMetaDataCommandValidator(ILocalizationService localizationService)
    {
        // UserId is required.
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));

        // MetaDataKeyId is required.
        RuleFor(x => x.MetaDataKeyId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.UserMetaData.MetaDataKeyId.Required"));

        // Value is required and must not exceed 1000 characters.
        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.UserMetaData.Value.Required"))
            .MaximumLength(1000)
            .WithMessage(localizationService.Translate("Validations.UserMetaData.Value.MaxLength"));
    }
}