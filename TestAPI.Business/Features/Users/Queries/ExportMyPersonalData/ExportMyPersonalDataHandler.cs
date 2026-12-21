using IronNet.Core.Interfaces;
using IronNet.Data.Privacy;
using MediatR;
using TestAPI.Business.Features.Users.Rules;

namespace TestAPI.Business.Features.Users.Queries.ExportMyPersonalData;

public class ExportMyPersonalDataHandler : IRequestHandler<ExportMyPersonalDataQuery, PersonalDataExport>
{
    private readonly IPersonalDataService _personalDataService;
    private readonly ICurrentUserService _currentUserService;
    private readonly UserBusinessRules _userBusinessRules;

    public ExportMyPersonalDataHandler(
        IPersonalDataService personalDataService,
        ICurrentUserService currentUserService,
        UserBusinessRules userBusinessRules)
    {
        _personalDataService = personalDataService;
        _currentUserService = currentUserService;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<PersonalDataExport> Handle(ExportMyPersonalDataQuery request, CancellationToken cancellationToken)
    {
        Guid.TryParse(_currentUserService.UserId, out var userId);
        await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);

        return await _personalDataService.ExportAsync(userId.ToString(), cancellationToken);
    }
}
