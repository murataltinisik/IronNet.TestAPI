using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.Logs.Queries.GetPaginate;

public class GetPaginateLogQueryValidator : PaginationValidator<GetPaginateLogQuery>
{
    public GetPaginateLogQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
    }
}