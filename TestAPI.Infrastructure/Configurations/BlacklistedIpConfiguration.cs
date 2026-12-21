using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Configurations;

public class BlacklistedIpConfiguration : IEntityTypeConfiguration<BlacklistedIp>
{
    public void Configure(EntityTypeBuilder<BlacklistedIp> builder)
    {
        // Table Name
        builder.ToTable("BlacklistedIps");

        // Has Key
        builder.HasKey(x => x.Id);

        // Has Indexes
        builder.HasIndex(x => x.IpAddress);

        // Columns
        builder.Property(x => x.IsAutomatic).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.IpAddress).IsRequired().HasMaxLength(45);
        builder.Property(x => x.Reason).IsRequired(false).HasMaxLength(500);
        builder.Property(x => x.ExpiresAt).IsRequired(false);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.DeletedAt).IsRequired(false);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}