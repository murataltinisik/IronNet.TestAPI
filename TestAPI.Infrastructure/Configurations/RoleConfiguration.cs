using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;
using TestAPI.Infrastructure.Seed;

namespace TestAPI.Infrastructure.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        // Table Name
        builder.ToTable("Roles");

        // Has Key
        builder.HasKey(x => x.Id);

        // Has Indexes
        builder.HasIndex(x => x.Key).IsUnique();

        // Columns
        builder.Property(x => x.Key).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(250);
        builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.DeletedAt).IsRequired(false);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);

        // Every key the [RequireRole] attributes use, written by the first migration.
        builder.HasData(AuthorizationSeed.Roles.Select(r => new Role
        {
            Id = r.Id,
            Key = r.Key,
            Description = r.Description,
            CreatedAt = AuthorizationSeed.SeededAt,
            UpdatedAt = AuthorizationSeed.SeededAt
        }));
    }
}