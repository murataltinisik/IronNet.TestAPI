using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Roles.Commands.Update;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Role.Id.Required"));

        // Role key is required and must not exceed 50 characters.
        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Role.Key.Required"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.Role.Key.MaxLength"));

        // Description is required and must not exceed 250 characters.
        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Role.Description.Required"))
            .MaximumLength(250)
            .WithMessage(localizationService.Translate("Validations.Role.Description.MaxLength"));
    }
}