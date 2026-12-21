using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.TwoFactorVerify;

public class TwoFactorVerifyCommandValidator : AbstractValidator<TwoFactorVerifyCommand>
{
    public TwoFactorVerifyCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Auth.Code.Required"));
    }
}