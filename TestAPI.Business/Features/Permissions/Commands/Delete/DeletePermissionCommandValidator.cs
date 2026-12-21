using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Permissions.Commands.Delete;

public class DeletePermissionCommandValidator : AbstractValidator<DeletePermissionCommand>
{
    public DeletePermissionCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Permission.Id.NotEmpty"));
    }
}