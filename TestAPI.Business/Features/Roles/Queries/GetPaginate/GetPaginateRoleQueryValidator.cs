using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.Roles.Queries.GetPaginate;

public class GetPaginateRoleQueryValidator : PaginationValidator<GetPaginateRoleQuery>
{
    public GetPaginateRoleQueryValidator(ILocalizationService localizationService)
        : base(localizationService) { }
}