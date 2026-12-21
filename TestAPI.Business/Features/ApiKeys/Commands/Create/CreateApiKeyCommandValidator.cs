using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.ApiKeys.Commands.Create;

public class CreateApiKeyCommandValidator : AbstractValidator<CreateApiKeyCommand>
{
    public CreateApiKeyCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.ApiKeys.Create.Name.Required"))
            .MaximumLength(200)
            .WithMessage(localizationService.Translate("Validations.ApiKeys.Create.Name.MaxLength"));

        RuleFor(x => x.ExpiresAt)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage(localizationService.Translate("Validations.ApiKeys.Create.ExpiresAt.MustBeFuture"))
            .When(x => x.ExpiresAt.HasValue);
    }
}