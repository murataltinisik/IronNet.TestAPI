using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserSettings.Commands.Create;

public class CreateUserSettingCommandValidator : AbstractValidator<CreateUserSettingCommand>
{
    public CreateUserSettingCommandValidator(ILocalizationService localizationService)
    {
        // Key must be a valid enum value.
        RuleFor(x => x.Key)
            .IsInEnum()
            .WithMessage(localizationService.Translate("Validations.UserSetting.Key.Invalid"));

        // Value is required and must not exceed 1000 characters.
        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.UserSetting.Value.Required"))
            .MaximumLength(1000)
            .WithMessage(localizationService.Translate("Validations.UserSetting.Value.MaxLength"));
    }
}