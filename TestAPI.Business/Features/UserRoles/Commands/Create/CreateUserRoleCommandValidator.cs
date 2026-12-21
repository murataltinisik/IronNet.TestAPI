using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserRoles.Commands.Create;

public class CreateUserRoleCommandValidator : AbstractValidator<CreateUserRoleCommand>
{
    public CreateUserRoleCommandValidator(ILocalizationService localizationService)
    {
        // User ID must be a valid non-empty GUID.
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));

        // Role ID must be a valid non-empty GUID.
        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Role.Id.Required"));
    }
}