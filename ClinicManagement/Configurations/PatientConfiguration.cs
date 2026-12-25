using ClinicManagement.Entities.Patients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(p => p.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(p => p.Email)
                .HasMaxLength(150);

            builder.HasIndex(p => p.Phone)
                .IsUnique();
        }
    }
}