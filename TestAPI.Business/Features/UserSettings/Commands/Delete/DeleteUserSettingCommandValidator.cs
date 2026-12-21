using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserSettings.Commands.Delete;

public class DeleteUserSettingCommandValidator : AbstractValidator<DeleteUserSettingCommand>
{
    public DeleteUserSettingCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Id.Required"));
    }
}