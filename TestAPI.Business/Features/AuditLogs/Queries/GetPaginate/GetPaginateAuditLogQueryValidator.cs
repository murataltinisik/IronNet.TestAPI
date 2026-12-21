using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.AuditLogs.Queries.GetPaginate;

public class GetPaginateAuditLogQueryValidator : PaginationValidator<GetPaginateAuditLogQuery>
{
    public GetPaginateAuditLogQueryValidator(ILocalizationService localizationService) : base(localizationService) {}
}