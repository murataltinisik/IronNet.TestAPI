using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.RefreshToken.Required"));
    }
}