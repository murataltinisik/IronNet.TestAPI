using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Infrastructure.Configurations;

public class BackupConfiguration : IEntityTypeConfiguration<Backup>
{
    public void Configure(EntityTypeBuilder<Backup> builder)
    {
        // Table Name
        builder.ToTable("Backups");

        // Has Key
        builder.HasKey(x => x.Id);
        
        // Has Index
        builder.HasIndex(x => new { x.CreatedUserId });
        builder.HasIndex(x => new { x.FileName }).IsUnique();

        // Has Columns
        builder.Property(x => x.CreatedUserId).IsRequired();
        builder.Property(x => x.FileSize).IsRequired(false);
        builder.Property(x => x.ProcessTime).IsRequired(false);
        builder.Property(x => x.FileName).IsRequired().HasMaxLength(255);
        builder.Property(x => x.FileType).IsRequired().HasConversion<int>().HasDefaultValue(BackupFileType.Zip);
        builder.Property(x => x.Status).IsRequired().HasConversion<int>().HasMaxLength(20).HasDefaultValue(BackupStatusType.Pending);
        builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        builder.Property(x => x.DeletedAt).IsRequired(false);
        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

        // Relations
        builder.HasOne(x => x.CreatedUser)
            .WithMany(x => x.Backups)
            .HasForeignKey(x => x.CreatedUserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}