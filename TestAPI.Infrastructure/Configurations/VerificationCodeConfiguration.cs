using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Configurations;

public class VerificationCodeConfiguration : IEntityTypeConfiguration<VerificationCode>
{
    public void Configure(EntityTypeBuilder<VerificationCode> builder)
    {
        // Table Name
        builder.ToTable("VerificationCodes");

        // Has Key
        builder.HasKey(x => x.Id);

        // Has Indexes
        builder.HasIndex(x => new { x.UserId, x.Type, x.IsUsed });
        builder.HasIndex(x => x.Expiration);

        // Columns
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Code).IsRequired(false).HasMaxLength(16);
        builder.Property(x => x.IsUsed).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.Expiration).IsRequired();
        builder.Property(x => x.Type).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.DeletedAt).IsRequired(false);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Relationships
        builder.HasOne(x => x.User)
            .WithMany(x => x.VerificationCodes)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}