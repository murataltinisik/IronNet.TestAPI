using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.Users.Queries.GetPaginate;

public class GetPaginateUserQueryValidator : PaginationValidator<GetPaginateUserQuery>
{
    public GetPaginateUserQueryValidator(ILocalizationService localizationService)
        : base(localizationService) { }
}