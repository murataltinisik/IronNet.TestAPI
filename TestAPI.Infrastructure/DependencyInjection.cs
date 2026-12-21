using IronNet.Core.Interfaces;
using IronNet.Data.Checkers;
using IronNet.Data.Privacy;
using IronNet.Data.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Infrastructure.Persistence;
using TestAPI.Infrastructure.Persistence.Repositories;

namespace TestAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
    {
        // Framework-provided: scaffolded by IronNet.CLI when the project
        // is created. Binds ApplicationDbContext to the SQL Server
        // connection string, following IronNet.Data's DbContext pattern.
        services.AddDbContext<ApplicationDbContext>(config =>
        {
            config.UseSqlServer(configuration.GetConnectionString("SqlServer"));
        });
        
        // Framework-provided: scaffolded by IronNet.CLI. Binds IronNet's
        // generic IUnitOfWork to this application's ApplicationDbContext,
        // so SaveChangesAsync commits all repositories' changes together.
        services.AddScoped<IUnitOfWork, UnitOfWork<ApplicationDbContext>>();

        // Framework-provided: KVKK/GDPR export and erasure over every entity marked
        // [DataSubject] / [PersonalData] (User, LoginHistory, Log, AuditLog…).
        services.AddIronNetPersonalData<ApplicationDbContext>();
        
        // Framework-provided: scaffolded by IronNet.CLI. Binds IronNet's
        // generic IDbConnectionChecker to this application's ApplicationDbContext,
        // so GetSystemInfo can verify database connectivity without coupling
        // directly to EF Core.
        services.AddScoped<IDbConnectionChecker, DbConnectionChecker<ApplicationDbContext>>();
        
        // Custom: application-specific repositories, added manually as
        // new entities/features are introduced.
        services.AddScoped<ILogRepository, LogRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBackupRepository, BackupRepository>();
        services.AddScoped<IApiKeyRepository, ApiKeyRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IUserSettingRepository, UserSettingRepository>();
        services.AddScoped<IMetaDataKeyRepository, MetaDataKeyRepository>();
        services.AddScoped<IUserMetaDataRepository, UserMetaDataRepository>();
        services.AddScoped<ILoginHistoryRepository, LoginHistoryRepository>();
        services.AddScoped<IBlacklistedIpRepository, BlacklistedIpRepository>();
        services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
        services.AddScoped<IVerificationCodeRepository, VerificationCodeRepository>();

        return services;
    }
}