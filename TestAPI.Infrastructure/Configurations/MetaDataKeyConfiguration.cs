using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Configurations;

public class MetaDataKeyConfiguration : IEntityTypeConfiguration<MetaDataKey>
{
    public void Configure(EntityTypeBuilder<MetaDataKey> builder)
    {
        // Table Name
        builder.ToTable("MetaDataKeys");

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
    }
}