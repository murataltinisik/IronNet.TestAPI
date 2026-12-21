using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.LoginHistories.Queries.GetPaginate;

public class GetPaginateLoginHistoryQueryValidator : PaginationValidator<GetPaginateLoginHistoryQuery>
{
    public GetPaginateLoginHistoryQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
        // UserId is optional but must be a valid non-empty GUID when provided.
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"))
            .When(x => x.UserId.HasValue);

        // Status is optional but must be a defined enum value when provided.
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage(localizationService.Translate("Validations.LoginHistory.Status.Invalid"))
            .When(x => x.Status.HasValue);
    }
}