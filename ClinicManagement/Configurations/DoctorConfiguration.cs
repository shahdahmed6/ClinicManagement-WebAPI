using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(d => d.Email).IsUnique();
            builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(d => d.Phone).IsUnique();
            builder.Property(d => d.Title).IsRequired().HasMaxLength(20).HasConversion<string>();

            // One clinic has many doctors. A clinic that still has doctors cannot be deleted (Restrict).
            builder.HasOne(d => d.Clinic)
                   .WithMany(c => c.Doctors)
                   .HasForeignKey(d => d.ClinicId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
