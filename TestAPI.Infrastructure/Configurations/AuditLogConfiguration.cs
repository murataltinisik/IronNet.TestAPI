using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        // Table Name
        builder.ToTable("AuditLogs");

        // Has Key
        builder.HasKey(x => x.Id);

        // Columns
        builder.Property(x => x.UserId).IsRequired(false);
        builder.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.EntityId).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Action).IsRequired().HasMaxLength(50);
        builder.Property(x => x.CommandName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.OldData).IsRequired(false);
        builder.Property(x => x.NewData).IsRequired(false);
        builder.Property(x => x.IpAddress).IsRequired(false).HasMaxLength(45);
        builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.DeletedAt).IsRequired(false);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Indexes
        builder.HasIndex(x => new { x.EntityName, x.EntityId });
        builder.HasIndex(x => x.UserId);

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}