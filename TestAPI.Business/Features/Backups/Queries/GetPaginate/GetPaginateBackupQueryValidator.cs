using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.Backups.Queries.GetPaginate;

public class GetPaginateBackupQueryValidator : PaginationValidator<GetPaginateBackupQuery>
{
    public GetPaginateBackupQueryValidator(ILocalizationService localizationService) : base(localizationService)
    {
    }
}