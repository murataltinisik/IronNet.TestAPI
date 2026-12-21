using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.UserMetaDatas.Queries.GetPaginateByUser;

public class GetPaginateUserMetaDataByUserQueryValidator : PaginationValidator<GetPaginateUserMetaDataByUserQuery>
{
    public GetPaginateUserMetaDataByUserQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"));
    }
}