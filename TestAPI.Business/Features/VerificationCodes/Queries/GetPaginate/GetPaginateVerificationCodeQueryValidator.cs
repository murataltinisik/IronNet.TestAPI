using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.VerificationCodes.Queries.GetPaginate;

public class GetPaginateVerificationCodeQueryValidator : PaginationValidator<GetPaginateVerificationCodeQuery>
{
    public GetPaginateVerificationCodeQueryValidator(ILocalizationService localizationService) 
        : base(localizationService) {}
}