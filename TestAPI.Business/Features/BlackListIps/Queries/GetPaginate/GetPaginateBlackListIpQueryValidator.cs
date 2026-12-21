using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.BlackListIps.Queries.GetPaginate;

public class GetPaginateBlackListIpQueryValidator : PaginationValidator<GetPaginateBlackListIpQuery>
{
    public GetPaginateBlackListIpQueryValidator(ILocalizationService localizationService) : base(localizationService) { }
}