using FluentValidation;
using IronNet.Core.Interfaces;
using IronNet.Core.Pagination;

namespace TestAPI.Business.Common.Validators;

public class PaginationValidator<T> : AbstractValidator<T> where T : IPaginatedRequest
{
    // Maximum number of items allowed per page, consistent with PaginationGuardBehavior.
    private const int MaxPageSize = 100;

    public PaginationValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Page)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Page.Required"))
            .GreaterThan(0)
            .WithMessage(localizationService.Translate("Validations.Common.Page.GreaterThan"));

        RuleFor(x => x.Size)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.Size.Required"))
            .GreaterThan(0)
            .WithMessage(localizationService.Translate("Validations.Common.Size.GreaterThan"))
            .LessThanOrEqualTo(MaxPageSize)
            .WithMessage(localizationService.Translate("Validations.Common.Size.MaxSize", MaxPageSize));
    }
}