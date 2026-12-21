using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Roles.Commands.Restore;

public class RestoreRoleCommandValidator : AbstractValidator<RestoreRoleCommand>
{
    public RestoreRoleCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Role.Id.Required"));
    }
}