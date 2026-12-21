using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserPermissions.Commands.Delete;

public class DeleteUserPermissionCommandValidator : AbstractValidator<DeleteUserPermissionCommand>
{
    public DeleteUserPermissionCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.UserPermission.Id.NotEmpty"));
    }
}