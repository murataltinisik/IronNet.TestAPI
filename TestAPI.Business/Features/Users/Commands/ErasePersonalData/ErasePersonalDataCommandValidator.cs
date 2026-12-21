using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.ErasePersonalData;

public class ErasePersonalDataCommandValidator : AbstractValidator<ErasePersonalDataCommand>
{
    public ErasePersonalDataCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));
    }
}
