using IronNet.Data.Privacy;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Commands.ErasePersonalData;

public class ErasePersonalDataHandler : IRequestHandler<ErasePersonalDataCommand, ErasePersonalDataResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPersonalDataService _personalDataService;
    private readonly ISessionService _sessionService;
    private readonly UserBusinessRules _userBusinessRules;

    public ErasePersonalDataHandler(
        IUserRepository userRepository,
        IPersonalDataService personalDataService,
        ISessionService sessionService,
        UserBusinessRules userBusinessRules)
    {
        _userRepository = userRepository;
        _personalDataService = personalDataService;
        _sessionService = sessionService;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<ErasePersonalDataResponse> Handle(ErasePersonalDataCommand request, CancellationToken cancellationToken)
    {
        // Tracked: the erasure loads the same instance, so these flags are saved with it in one SaveChanges.
        User user = await _userBusinessRules.MustBeByIdAsync(request.Id, withDeleted: true, cancellationToken: cancellationToken);

        // The row stays (audit logs and backups point at it) but can never sign in again.
        user.IsActive = false;
        user.IsLocked = true;
        user.IsTwoFactorEnabled = false;
        user.Password = string.Empty;
        if (!user.IsDeleted)
            await _userRepository.DeleteAsync(user, cancellationToken: cancellationToken);

        ErasureReport report = await _personalDataService.EraseAsync(request.Id.ToString(), cancellationToken);

        // Existing access tokens stop working at the next request.
        await _sessionService.EndAsync(request.Id, cancellationToken);

        return new ErasePersonalDataResponse { Id = request.Id, Anonymized = report.Anonymized, Deleted = report.Deleted };
    }
}
