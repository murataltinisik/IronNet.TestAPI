using IronNet.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.DataAccess.Services.Implementations;

public class LoginHistoryService : ILoginHistoryService
{
    private readonly IIpService _ipService;
    private readonly IUserAgentService _userAgentService;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILoginHistoryRepository _loginHistoryRepository;

    public LoginHistoryService(
        IIpService ipService,
        IUserAgentService userAgentService,
        IServiceScopeFactory serviceScopeFactory,
        ILoginHistoryRepository loginHistoryRepository)
    {
        _ipService = ipService;
        _userAgentService = userAgentService;
        _serviceScopeFactory = serviceScopeFactory;
        _loginHistoryRepository = loginHistoryRepository;
    }

    public async Task<LoginHistory> SaveAsync(Guid? userId, string identifier, LoginStatusType status)
    {
        // Opens a fresh DI scope so the history write gets its own DbContext and
        // transaction — completely isolated from the main request transaction.
        // This way a rollback on the main flow never takes the history record with it.
        using IServiceScope scope = _serviceScopeFactory.CreateScope();
        ILoginHistoryRepository repo = scope.ServiceProvider.GetRequiredService<ILoginHistoryRepository>();
        IUnitOfWork unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        LoginHistory loginHistory = await repo.AddAsync(CreateEntry(userId, identifier, status));

        // Manually save here because TransactionBehavior won't run for this scope —
        // the history must be persisted even when the main request throws.
        await unitOfWork.SaveChangesAsync();

        // Return created login history
        return loginHistory;
    }

    public async Task<LoginHistory> AddAsync(Guid userId, string identifier, LoginStatusType status, CancellationToken cancellationToken = default)
    {
        // Uses the request-scoped repository, so the entry is tracked by the same
        // DbContext as the rest of the request (e.g. the newly created user).
        // No SaveChanges here — TransactionBehavior persists it together with the
        // main flow, and EF Core orders the inserts to satisfy the foreign key.
        return await _loginHistoryRepository.AddAsync(CreateEntry(userId, identifier, status), cancellationToken);
    }

    /// <summary>
    /// Builds a login history entry enriched with the current request's
    /// IP address and parsed user agent details.
    /// </summary>
    private LoginHistory CreateEntry(Guid? userId, string identifier, LoginStatusType status)
    {
        // Read once and reuse for all three parsing calls.
        string? userAgent = _ipService.GetUserAgent();

        return new LoginHistory
        {
            // Generated client-side so the Id is available immediately,
            // even before the entry is persisted (e.g. for caching).
            Id = Guid.NewGuid(),
            Status = status,
            UserId = userId,
            Identifier = identifier,
            UserAgent = userAgent,
            IpAddress = _ipService.GetIpAddress(),
            Browser = _userAgentService.GetBrowser(userAgent),
            DeviceType = _userAgentService.GetDeviceType(userAgent),
            OperatingSystem = _userAgentService.GetOperatingSystem(userAgent),
        };
    }
}