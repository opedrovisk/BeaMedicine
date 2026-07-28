using BeaMedicine.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BeaMedicine.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).IsRequired();

            builder.Property(u => u.Name).IsRequired().HasMaxLength(150);

            builder.Property(u => u.Email).IsRequired().HasMaxLength(150);

            builder.HasIndex(u => u.Email).IsUnique();

            builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.Property(u => u.BirthDate).IsRequired();

            builder.Property(u => u.CEP).IsRequired().HasMaxLength(10);

            builder.Property(u => u.ProfilePictureUrl).HasMaxLength(300);

            builder.HasDiscriminator<string>("UserType")
                   .HasValue<Doctor>("Doctor")
                   .HasValue<Patient>("Patient")
                   .HasValue<Recepcionist>("Recepcionist");

            builder.Property(u => u.IdentityUserId)
                   .IsRequired()
                   .HasMaxLength(450);
        }
    }
}