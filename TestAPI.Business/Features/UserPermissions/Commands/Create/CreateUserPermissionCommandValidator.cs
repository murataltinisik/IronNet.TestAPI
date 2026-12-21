using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserPermissions.Commands.Create;

public class CreateUserPermissionCommandValidator : AbstractValidator<CreateUserPermissionCommand>
{
    public CreateUserPermissionCommandValidator(ILocalizationService localizationService)
    {
        // User ID must be a valid non-empty GUID.
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));

        // Permission ID must be a valid non-empty GUID.
        RuleFor(x => x.PermissionId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Permission.Id.NotEmpty"));
    }
}