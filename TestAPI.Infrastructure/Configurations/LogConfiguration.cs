using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Configurations;

public class LogConfiguration : IEntityTypeConfiguration<Log>
{
    public void Configure(EntityTypeBuilder<Log> builder)
    {
        // Table Name
        builder.ToTable("Logs");

        // Has Key
        builder.HasKey(x => x.Id);
        
        // Has Indexes
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.CorrelationId);
        builder.HasIndex(x => x.Level);

        // Columns
        builder.Property(x => x.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        builder.Property(x => x.Level).IsRequired().HasColumnName("Level");
        builder.Property(x => x.Message).HasColumnName("Message");
        builder.Property(x => x.Exception).HasColumnName("Exception");
        builder.Property(x => x.CreatedAt).IsRequired().HasColumnName("CreatedAt");
        builder.Property(x => x.UserId).IsRequired(false).HasColumnName("UserId");
        builder.Property(x => x.IpAddress).IsRequired(false).HasMaxLength(45).HasColumnName("IpAddress");
        builder.Property(x => x.RequestPath).IsRequired(false).HasMaxLength(250).HasColumnName("RequestPath");
        builder.Property(x => x.UserAgent).IsRequired(false).HasMaxLength(500).HasColumnName("UserAgent");
        builder.Property(x => x.RequestMethod).IsRequired(false).HasColumnName("RequestMethod");
        builder.Property(x => x.ResponseStatusCode).IsRequired(false).HasColumnName("ResponseStatusCode");
        builder.Property(x => x.ExecutionTimeMs).IsRequired(false).HasColumnName("ExecutionTimeMs");
        builder.Property(x => x.Environment).IsRequired(false).HasMaxLength(100).HasColumnName("Environment");
        builder.Property(x => x.CorrelationId).IsRequired(false).HasColumnName("CorrelationId");

        // Query Filter
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}