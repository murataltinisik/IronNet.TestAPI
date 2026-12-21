using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.UpdatePassword;

public class UpdatePasswordUserCommandValidator : AbstractValidator<UpdatePasswordUserCommand>
{
    public UpdatePasswordUserCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));

        // New password must meet complexity requirements.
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

        // Password confirmation must match the new password.
        RuleFor(x => x.NewPasswordConfirm)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.ResetPassword.NewPasswordConfirm.Required"))
            .Equal(x => x.NewPassword)
            .WithMessage(localizationService.Translate("Validations.Auth.ResetPassword.NewPasswordConfirm.Mismatch"));
    }
}