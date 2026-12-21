using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.SendEmailChange;

public class SendEmailChangeCommandValidator : AbstractValidator<SendEmailChangeCommand>
{
    public SendEmailChangeCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.Required"))
            .EmailAddress()
            .WithMessage(localizationService.Translate("Validations.Auth.Email.InvalidFormat"))
            .MaximumLength(150)
            .WithMessage(localizationService.Translate("Validations.Auth.Email.MaxLength"));
    }
}