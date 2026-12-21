using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.MetaDataKeys.Queries.GetPaginate;

public class GetPaginateMetaDataKeyQueryValidator : PaginationValidator<GetPaginateMetaDataKeyQuery>
{
    public GetPaginateMetaDataKeyQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
    }
}