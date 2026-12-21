using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
    
    public DbSet<Log> Logs { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Backup> Backups { get; set; }
    public DbSet<ApiKey> ApiKeys { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserSetting> UserSettings { get; set; }
    public DbSet<MetaDataKey> MetaDataKeys { get; set; }
    public DbSet<UserMetaData> UserMetaDatas { get; set; }
    public DbSet<LoginHistory> LoginHistories { get; set; }
    public DbSet<BlacklistedIp> BlacklistedIps { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }
    public DbSet<VerificationCode> VerificationCodes { get; set; }

    // The IEntityTypeConfiguration classes in Configurations (keys, lengths, unique indexes,
    // soft-delete filters, seed data) only take effect when they are applied here.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}