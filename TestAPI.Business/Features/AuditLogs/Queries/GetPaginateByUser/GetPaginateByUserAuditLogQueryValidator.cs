using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.AuditLogs.Queries.GetPaginateByUser;

public class GetPaginateByUserAuditLogQueryValidator : PaginationValidator<GetPaginateByUserAuditLogQuery>
{
    public GetPaginateByUserAuditLogQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"))
            .Must(id => id != Guid.Empty)
            .WithMessage(localizationService.Translate("Validations.Common.UserId.InvalidFormat"))
            .When(x => x.UserId != Guid.Empty);
    }
}