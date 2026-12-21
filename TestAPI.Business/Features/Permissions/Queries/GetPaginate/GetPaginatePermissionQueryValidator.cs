using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.Permissions.Queries.GetPaginate;

public class GetPaginatePermissionQueryValidator : PaginationValidator<GetPaginatePermissionQuery>
{
    public GetPaginatePermissionQueryValidator(ILocalizationService localizationService)
        : base(localizationService) { }
}