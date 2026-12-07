using BeaMedicine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeaMedicine.Infrastructure.Data.Configurations
{
    public class ScheduleBlockConfiguration : IEntityTypeConfiguration<ScheduleBlock>
    {
        public void Configure(EntityTypeBuilder<ScheduleBlock> builder)
        {
            builder.ToTable("ScheduleBlocks");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.StartUtc).IsRequired().HasConversion(UtcConverters.Required);

            builder.Property(b => b.EndUtc).IsRequired().HasConversion(UtcConverters.Required);

            builder.Property(b => b.Reason).IsRequired().HasMaxLength(200);

            builder.HasOne<Doctor>().WithMany().HasForeignKey(b => b.DoctorId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
