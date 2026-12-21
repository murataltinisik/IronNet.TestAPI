using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.ForgotPassword.Email.Required"))
            .EmailAddress()
            .WithMessage(localizationService.Translate("Validations.Auth.ForgotPassword.Email.InvalidFormat"))
            .MaximumLength(150)
            .WithMessage(localizationService.Translate("Validations.Auth.ForgotPassword.Email.MaxLength"));
    }
}