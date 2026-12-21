using IronNet.Core.Interfaces;
using Microsoft.Extensions.Logging;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Services.Implementations;

/// <summary>
/// TestAPI's concrete implementation of <see cref="IHoneypotTrapHandler"/>.
/// Blacklists the caller's IP and logs the event whenever a honeypot
/// trap endpoint is hit. This is the application-specific half of the
/// honeypot feature — IronNet's HoneypotMiddleware only detects the hit
/// and delegates here, since it has no knowledge of BlacklistedIp.
/// </summary>
public class HoneypotTrapHandler : IHoneypotTrapHandler
{
    private readonly IBlacklistedIpRepository _blacklistedIpRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<HoneypotTrapHandler> _logger;

    public HoneypotTrapHandler(
        IBlacklistedIpRepository blacklistedIpRepository,
        IUnitOfWork unitOfWork,
        ILogger<HoneypotTrapHandler> logger)
    {
        _blacklistedIpRepository = blacklistedIpRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task OnTrapHitAsync(string ipAddress, string path, string? userAgent, CancellationToken cancellationToken)
    {
        // Log first, so we can see whether this is the bot's first hit or a repeat.
        _logger.LogWarning(
            "Honeypot trap hit: IP={IpAddress}, Path={Path}, UserAgent={UserAgent}",
            ipAddress, path, userAgent);

        // No need to add another entry if this IP is already actively blacklisted.
        var alreadyBlacklisted = await _blacklistedIpRepository.AnyAsync(
            predicate: x => x.IpAddress == ipAddress && x.IsActive,
            cancellationToken: cancellationToken
        );

        if (alreadyBlacklisted)
        {
            return;
        }

        var entry = new BlacklistedIp
        {
            IpAddress = ipAddress,
            Reason = $"Honeypot trap hit: {path}",
            IsAutomatic = true,
            IsActive = true,
            ExpiresAt = null 
        };

        await _blacklistedIpRepository.AddAsync(entry, cancellationToken);
        
        // without this, the entry never actually gets persisted to the DB
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}