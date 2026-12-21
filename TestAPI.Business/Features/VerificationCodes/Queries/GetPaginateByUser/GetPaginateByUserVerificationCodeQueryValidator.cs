using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.VerificationCodes.Queries.GetPaginateByUser;

public class GetPaginateByUserVerificationCodeQueryValidator : PaginationValidator<GetPaginateByUserVerificationCodeQuery>
{
    public GetPaginateByUserVerificationCodeQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.Common.UserId.Required"))
            .Must(id => id != Guid.Empty)
            .WithMessage(localizationService.Translate("Validations.Common.UserId.InvalidFormat"))
            .When(x => x.UserId != Guid.Empty);
    }
}