using System.Reflection;
using FluentValidation;
using IronNet.Behaviors;
using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using IronNet.Utilities;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TestAPI.Business.Behaviors;
using TestAPI.Business.DataAccess.Services.Implementations;
using TestAPI.Business.DataAccess.Services.Abstractions;

namespace TestAPI.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        // Framework-provided: scaffolded by IronNet.CLI.
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddMediatR(config =>
        {
            // Framework-provided: scaffolded by IronNet.CLI.
            config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            
            // Must run first, ahead of every other behavior (including RateLimitBehavior),
            // so the measured elapsed time reflects the entire pipeline — validation,
            // caching, rate limiting, everything — rather than just the inner handler.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));

            // Framework-provided: scaffolded by IronNet.CLI. General-purpose
            // pipeline behaviors from IronNet.Behaviors, applied to every
            // command/query in the pipeline order below.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(RateLimitBehavior<,>));
            
            // Per-account brute-force protection for login-style requests
            // (IBruteForceProtectedRequest). Placed before RequireRecaptchaBehavior:
            // checking a lock is a single cheap Redis read, so a locked account
            // is rejected without spending a call to Google's reCAPTCHA API.
            // It wraps everything after it, but only InvalidCredentialsException
            // thrown by the handler increments the failure counter.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(BruteForceProtectionBehavior<,>));
            
            // Runs right after rate limiting and before authentication: the
            // endpoints that need reCAPTCHA (login, register, password reset)
            // are mostly anonymous, so bots should be rejected here, before
            // any validation, database access, or handler logic is spent on them.
            // Only acts on requests marked [RequireRecaptcha]; all others pass through.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(RequireRecaptchaBehavior<,>));
            
            // Checked before AuthorizationBehavior — if the request is marked
            // [AllowApiKey] and a valid API key is supplied, it's authenticated
            // here instead of via JWT, so AuthorizationBehavior's normal JWT/role
            // check must not run for it.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ApiKeyVerificationBehavior<,>));
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));

            // Framework-provided. Runs immediately after AuthorizationBehavior —
            // a token can be valid (correctly signed, not expired) while the
            // account behind it has since been deactivated or locked, so this
            // check must happen right after authentication is confirmed but
            // before any further processing. Reads user status from cache,
            // written by this application's login handler.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UserVerificationBehavior<,>));

            // Custom: application-specific. Runs right after UserVerificationBehavior —
            // a token can be valid and the account active while the session it
            // belongs to has since been terminated remotely (RemoteLogout) from
            // another device. Checks that the session key for the token's
            // userId + sid claims still exists in Redis; if not, the request is
            // rejected before any further processing. Anonymous requests (login,
            // register, refresh) pass through. Lives in TestAPI rather than IronNet
            // because sessions are tied to this project's LoginHistory entity.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(SessionBehavior<,>));

            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(XssSanitizationBehavior<,>));
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(SqlInjectionGuardBehavior<,>));
            
            // Rejects paginated requests asking for more than the maximum page
            // size, before validation or caching run. Must precede
            // CachingBehavior so an oversized page can never be served from cache.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PaginationGuardBehavior<,>));

            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(IdempotencyBehavior<,>));
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));

            // Custom: application-specific behaviors, tied to this
            // project's own entities (AuditLog) and therefore not part
            // of the framework itself.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AuditBehavior<,>));

            // Framework-provided. CacheRemoveBehavior goes before (outside) TransactionBehavior:
            // inside it the cache would be cleared before the commit, and a read in between
            // would cache the old data again.
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(CacheRemoveBehavior<,>));
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        });

        // Framework-provided: scaffolded by IronNet.CLI.
        services.AddAutoMapper(config => { }, Assembly.GetExecutingAssembly());

        // Scans this assembly for classes marked with [BusinessRule] (e.g.
        // CategoryBusinessRules, UserBusinessRules) and registers each one as
        // a scoped service automatically, so new rule classes are picked up
        // without needing a manual DI registration for each one.
        services.AddClassesWithAttribute<BusinessRuleAttribute>(Assembly.GetExecutingAssembly());

        // TestAPI's concrete implementation of IronNet's IHoneypotTrapHandler.
        // HoneypotMiddleware (in IronNet.Middleware) calls this interface when
        // a trap endpoint is hit, but has no knowledge of BlacklistedIp itself —
        // this is where that gap gets filled. Scoped because it depends on
        // IBlacklistedIpRepository/IUnitOfWork, both Scoped.
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IHoneypotTrapHandler, HoneypotTrapHandler>();
        services.AddScoped<ILoginHistoryService, LoginHistoryService>();
        services.AddScoped<IClaimsBuilderService, ClaimsBuilderService>();
        services.AddScoped<IVerificationCodeService, VerificationCodeService>();
        services.AddScoped<IUserSessionCacheService, UserSessionCacheService>();
        
        return services;
    }
}