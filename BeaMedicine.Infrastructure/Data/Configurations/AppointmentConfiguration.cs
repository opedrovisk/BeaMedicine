using BeaMedicine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Infrastructure.Data.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.AppointmentDate).IsRequired().HasConversion(UtcConverters.Required);

            builder.Property(a => a.CheckedInAtUtc).HasConversion(UtcConverters.Optional);

            builder.Property(a => a.ReportReleasedAtUtc).HasConversion(UtcConverters.Optional);

            builder.Property(a => a.OriginalAppointmentDate).HasConversion(UtcConverters.Optional);

            builder.Property(a => a.Description).HasMaxLength(500);

            builder.Property(a => a.Status).IsRequired().HasConversion<string>();

            builder.Property(a => a.Observations).HasMaxLength(1000);

            builder.Property(a => a.CancellationReason).HasMaxLength(500);

            builder.Property(a => a.DoctorId).IsRequired();

            builder.Property(a => a.PatientId).IsRequired();

            builder.HasOne<Doctor>().WithMany().HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Patient>().WithMany().HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}