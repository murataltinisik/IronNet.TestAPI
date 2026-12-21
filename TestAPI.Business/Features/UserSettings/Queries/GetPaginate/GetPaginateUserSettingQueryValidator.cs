using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.UserSettings.Queries.GetPaginate;

public class GetPaginateUserSettingQueryValidator : PaginationValidator<GetPaginateUserSettingQuery>
{
    public GetPaginateUserSettingQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
    }
}