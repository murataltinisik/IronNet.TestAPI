using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.UserSessions.Queries.GetPaginate;

public class GetPaginateSessionQueryValidator : PaginationValidator<GetPaginateSessionQuery>
{
    public GetPaginateSessionQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
    }
}