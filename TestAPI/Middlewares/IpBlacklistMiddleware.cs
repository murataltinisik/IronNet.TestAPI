using IronNet.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using TestAPI.Business.DataAccess.Repositories.Interfaces;

namespace TestAPI.Middlewares;

/// <summary>
/// Rejects any request originating from a blacklisted IP address at the
/// earliest possible point in the pipeline, before any further
/// processing (authentication, MediatR, etc.) occurs. Backed by the
/// database (BlacklistedIps table) rather than a cache, since this is a
/// deliberate, persistent administrative decision that must never be
/// silently lost (e.g. if a cache were flushed).
/// </summary>
public class IpBlacklistMiddleware
{
    private readonly RequestDelegate _next;

    public IpBlacklistMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IIpService ipService,
        IBlacklistedIpRepository blacklistedIpRepository,
        ILocalizationService localizationService)
    {
        string? ipAddress = ipService.GetIpAddress();

        if (ipAddress is not null)
        {
            bool isBlacklisted = await blacklistedIpRepository.AnyAsync(
                predicate: b => b.IpAddress == ipAddress
                                && b.IsActive
                                && (b.ExpiresAt == null || b.ExpiresAt > DateTime.UtcNow),
                cancellationToken: context.RequestAborted);

            if (isBlacklisted)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                // Note: this middleware intentionally runs before
                // RequestLocalizationMiddleware, so CurrentLocale won't
                // yet reflect the caller's Accept-Language header here —
                // the message falls back to the configured default
                // language, which is an acceptable tradeoff for a
                // blocked/malicious request.
                string message = localizationService.Translate("Exceptions.Request.AccessDenied");
                await context.Response.WriteAsync($"{{\"success\":false,\"message\":\"{message}\"}}");

                return;
            }
        }

        await _next(context);
    }
}