using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.VerifyEmail;

public class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>
{
    public VerifyEmailCommandValidator(ILocalizationService localizationService)
    {
        // Verification code is required and must be exactly 8 characters.
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.VerificationCode.Required"))
            .Length(8)
            .WithMessage(localizationService.Translate("Validations.Common.VerificationCode.InvalidLength", 8));
    }
}