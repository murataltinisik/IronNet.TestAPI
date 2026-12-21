using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;
using TestAPI.Infrastructure.Seed;

namespace TestAPI.Infrastructure.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        // Table Name
        builder.ToTable("Permissions");

        // Has Key
        builder.HasKey(x => x.Id);

        // Has Indexes
        builder.HasIndex(x => x.Key).IsUnique();

        // Columns
        builder.Property(x => x.Id).IsRequired();
        builder.Property(x => x.Key).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(250);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();
        builder.Property(x => x.DeletedAt);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);

        // Every key the [RequirePermission] attributes use, written by the first migration.
        builder.HasData(AuthorizationSeed.Permissions.Select(r => new Permission
        {
            Id = r.Id,
            Key = r.Key,
            Description = r.Description,
            CreatedAt = AuthorizationSeed.SeededAt,
            UpdatedAt = AuthorizationSeed.SeededAt
        }));
    }
}