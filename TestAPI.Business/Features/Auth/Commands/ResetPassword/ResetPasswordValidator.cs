using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.ResetPassword;

public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.Required"))
            .EmailAddress()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.InvalidFormat"))
            .MaximumLength(150)
            .WithMessage(localizationService.Translate("Validations.Auth.Email.MaxLength"));

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Code.Required"))
            .Length(8)
            .WithMessage(localizationService.Translate("Validations.Auth.Code.InvalidLength", 8));

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Password.Required"))
            .MinimumLength(8)
            .WithMessage(localizationService.Translate("Validations.Auth.Password.MinLength"))
            .MaximumLength(100)
            .WithMessage(localizationService.Translate("Validations.Auth.Password.MaxLength"))
            .Matches("[A-Z]")
            .WithMessage(localizationService.Translate("Validations.Auth.Password.RequiresUppercase"))
            .Matches("[a-z]")
            .WithMessage(localizationService.Translate("Validations.Auth.Password.RequiresLowercase"))
            .Matches("[0-9]")
            .WithMessage(localizationService.Translate("Validations.Auth.Password.RequiresDigit"))
            .Matches("[^a-zA-Z0-9]")
            .WithMessage(localizationService.Translate("Validations.Auth.Password.RequiresSpecialChar"));

        RuleFor(x => x.NewPasswordConfirm)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.ResetPassword.NewPasswordConfirm.Required"))
            .Equal(x => x.NewPassword)
            .WithMessage(localizationService.Translate("Validations.Auth.ResetPassword.NewPasswordConfirm.Mismatch"));
    }
}