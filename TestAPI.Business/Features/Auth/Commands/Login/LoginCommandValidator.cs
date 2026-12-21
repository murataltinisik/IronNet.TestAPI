using System.Text.RegularExpressions;
using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    private static readonly Regex EmailPattern = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled);

    public LoginCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.UniqueValue)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Login.UniqueValue.Required"))
            .MinimumLength(3)
            .WithMessage(localizationService.Translate("Validations.Auth.Login.UniqueValue.MinLength"))
            .MaximumLength(150)
            .WithMessage(localizationService.Translate("Validations.Auth.Login.UniqueValue.MaxLength"))
            .Must(value => !value!.Contains('@') || EmailPattern.IsMatch(value))
            .WithMessage(localizationService.Translate("Validations.Auth.Login.UniqueValue.InvalidEmailFormat"))
            .When(x => !string.IsNullOrWhiteSpace(x.UniqueValue) && x.UniqueValue.Contains('@'));

        // Only presence and an upper bound: the password policy belongs to register and password
        // changes. Checking it here would lock out accounts created under an older policy and
        // tell attackers which guesses to skip.
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Login.Password.Required"))
            .MaximumLength(100)
            .WithMessage(localizationService.Translate("Validations.Auth.Login.Password.MaxLength"));
    }
}