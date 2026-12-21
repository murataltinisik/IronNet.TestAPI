using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Queries.ExportPersonalData;

public class ExportPersonalDataQueryValidator : AbstractValidator<ExportPersonalDataQuery>
{
    public ExportPersonalDataQueryValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));
    }
}
