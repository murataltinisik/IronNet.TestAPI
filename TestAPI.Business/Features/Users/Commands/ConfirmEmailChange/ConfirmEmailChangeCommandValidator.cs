using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.ConfirmEmailChange;

public class ConfirmEmailChangeCommandValidator : AbstractValidator<ConfirmEmailChangeCommand>
{
    public ConfirmEmailChangeCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.Required"))
            .EmailAddress()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.InvalidFormat"))
            .MaximumLength(150)
            .WithMessage(localizationService.Translate("Validations.Auth.Email.MaxLength"));

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.VerificationCode.Required"))
            .Length(8)
            .WithMessage(localizationService.Translate("Validations.Common.VerificationCode.InvalidLength", 8));
    }
}