using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Permissions.Commands.Update;

public class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Permission.Id.NotEmpty"));

        // Permission key is required and must not exceed 50 characters.
        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Permission.Key.NotEmpty"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.Permission.Key.MaxLength"));

        // Description is required and must not exceed 250 characters.
        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Permission.Description.NotEmpty"))
            .MaximumLength(250)
            .WithMessage(localizationService.Translate("Validations.Permission.Description.MaxLength"));
    }
}