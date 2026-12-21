using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.Create;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator(ILocalizationService localizationService)
    {
        // First name is required and must not exceed 50 characters.
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.User.FirstName.Required"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.User.FirstName.MaxLength"));

        // Last name is required and must not exceed 50 characters.
        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.User.LastName.Required"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.User.LastName.MaxLength"));

        // Email is required, must be valid format and not exceed 150 characters.
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.Required"))
            .EmailAddress()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.InvalidFormat"))
            .MaximumLength(150)
            .WithMessage(localizationService.Translate("Validations.Auth.Email.MaxLength"));

        // Username is required and must not exceed 50 characters.
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.User.Username.Required"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.User.Username.MaxLength"));

        // Password is required and must meet complexity requirements.
        RuleFor(x => x.Password)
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
    }
}