using BeaMedicine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeaMedicine.Infrastructure.Data.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications");

            builder.HasKey(n => n.Id);

            builder.Property(n => n.Title).IsRequired().HasMaxLength(150);

            builder.Property(n => n.Message).IsRequired().HasMaxLength(500);

            builder.Property(n => n.CreatedAtUtc).IsRequired().HasConversion(UtcConverters.Required);

            builder.HasIndex(n => n.UserId);
        }
    }
}
