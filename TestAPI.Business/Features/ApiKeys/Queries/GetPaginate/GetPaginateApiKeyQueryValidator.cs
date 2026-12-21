using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.ApiKeys.Queries.GetPaginate;

public class GetPaginateApiKeyQueryValidator : PaginationValidator<GetPaginateApiKeyQuery>
{
    public GetPaginateApiKeyQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
    }
}