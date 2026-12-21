using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Permissions.Commands.Restore;

public class RestorePermissionCommandValidator : AbstractValidator<RestorePermissionCommand>
{
    public RestorePermissionCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Permission.Id.NotEmpty"));
    }
}