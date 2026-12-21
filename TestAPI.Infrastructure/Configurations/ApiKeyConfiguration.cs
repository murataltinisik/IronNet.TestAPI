using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Configurations;

public class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
{
    public void Configure(EntityTypeBuilder<ApiKey> builder)
    {
        // Table Name
        builder.ToTable("ApiKeys");

        // Has Key
        builder.HasKey(x => x.Id);

        // Has Indexes
        builder.HasIndex(x => x.CreatedById);
        builder.Property(x => x.SecretHash).IsRequired().HasMaxLength(255);

        // Columns
        builder.Property(x => x.CreatedById).IsRequired();
        builder.Property(x => x.SecretHash).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.ExpiresAt).IsRequired(false);
        builder.Property(x => x.LastUsedAt).IsRequired(false);
        builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.DeletedAt).IsRequired(false);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}