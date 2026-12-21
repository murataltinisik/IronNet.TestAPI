using System.Text.RegularExpressions;
using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    private static readonly Regex EmailPattern = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled);

    // Only letters (including Turkish characters) and spaces — no digits
    // or symbols in a person's name.
    private static readonly Regex NamePattern = new(
        @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$",
        RegexOptions.Compiled);

    // Letters, digits, underscore, and dot — a fairly standard, permissive
    // username charset.
    private static readonly Regex UsernamePattern = new(
        @"^[a-zA-Z0-9_.]+$",
        RegexOptions.Compiled);

    public RegisterCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Name.Required"))
            .MinimumLength(2)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Name.MinLength"))
            .MaximumLength(40)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Name.MaxLength"))
            .Matches(NamePattern)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Name.InvalidFormat"));

        RuleFor(x => x.Surname)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Surname.Required"))
            .MinimumLength(2)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Surname.MinLength"))
            .MaximumLength(40)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Surname.MaxLength"))
            .Matches(NamePattern)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Surname.InvalidFormat"));

        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Username.Required"))
            .MinimumLength(3)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Username.MinLength"))
            .MaximumLength(40)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Username.MaxLength"))
            .Matches(UsernamePattern)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Username.InvalidFormat"));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Email.Required"))
            .MaximumLength(150)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Email.MaxLength"))
            .Matches(EmailPattern)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Email.InvalidFormat"));

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Password.Required"))
            .MinimumLength(8)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Password.MinLength"))
            .MaximumLength(100)
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Password.MaxLength"))
            .Matches("[A-Z]")
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Password.RequiresUppercase"))
            .Matches("[a-z]")
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Password.RequiresLowercase"))
            .Matches("[0-9]")
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Password.RequiresDigit"))
            .Matches("[^a-zA-Z0-9]")
            .WithMessage(localizationService.Translate("Validations.Auth.Register.Password.RequiresSpecialChar"));
    }
}