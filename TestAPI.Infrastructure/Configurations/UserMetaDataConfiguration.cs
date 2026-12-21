using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Configurations;

public class UserMetaDataConfiguration : IEntityTypeConfiguration<UserMetaData>
{
    public void Configure(EntityTypeBuilder<UserMetaData> builder)
    {
        // Table Name
        builder.ToTable("UserMetaDatas");

        // Has Key
        builder.HasKey(x => x.Id);

        // Has Indexes
        builder.HasIndex(x => new { x.UserId, x.MetaDataKeyId }).IsUnique();

        // Columns
        builder.Property(x => x.Id).IsRequired();
        builder.Property(x => x.Value).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();
        builder.Property(x => x.DeletedAt);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Relations
        builder.HasOne(x => x.User)
            .WithMany(x => x.UserMetaDatas)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.MetaDataKey)
            .WithMany(x => x.UserMetaDatas)
            .HasForeignKey(x => x.MetaDataKeyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}