using IronNet.Data.Privacy;
using MediatR;
using TestAPI.Business.Features.Users.Rules;

namespace TestAPI.Business.Features.Users.Queries.ExportPersonalData;

public class ExportPersonalDataHandler : IRequestHandler<ExportPersonalDataQuery, PersonalDataExport>
{
    private readonly IPersonalDataService _personalDataService;
    private readonly UserBusinessRules _userBusinessRules;

    public ExportPersonalDataHandler(IPersonalDataService personalDataService, UserBusinessRules userBusinessRules)
    {
        _personalDataService = personalDataService;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<PersonalDataExport> Handle(ExportPersonalDataQuery request, CancellationToken cancellationToken)
    {
        // Deleted accounts are included: their rows are still the person's data.
        await _userBusinessRules.MustBeByIdAsync(request.Id, withDeleted: true, cancellationToken: cancellationToken);

        return await _personalDataService.ExportAsync(request.Id.ToString(), cancellationToken);
    }
}
