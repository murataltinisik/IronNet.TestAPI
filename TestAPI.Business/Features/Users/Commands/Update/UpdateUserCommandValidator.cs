using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.Update;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator(ILocalizationService localizationService)
    {
        // The ID must be a valid non-empty GUID.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));

        // First name is required and must not exceed 50 characters.
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.User.FirstName.Required"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.User.FirstName.MaxLength"));

        // Last name is required and must not exceed 50 characters.
        RuleFor(x => x.Surname)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.User.LastName.Required"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.User.LastName.MaxLength"));

        // Username is required and must not exceed 50 characters.
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.User.Username.Required"))
            .MaximumLength(50)
            .WithMessage(localizationService.Translate("Validations.User.Username.MaxLength"));
    }
}