using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserRoles.Commands.Delete;

public class DeleteUserRoleCommandValidator : AbstractValidator<DeleteUserRoleCommand>
{
    public DeleteUserRoleCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.UserRole.Id.Required"));
    }
}