using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Specialization)
                .IsRequired();


            builder.Property(d=>d.LicenseNumber)
                .IsRequired();

            builder.HasOne(d => d.Schedule)
                .WithOne(s => s.Doctor)
                .HasForeignKey<Schedule>(d => d.DoctorId);

            builder.HasOne(d => d.MedicalHistory)
                .WithOne(m => m.Doctor)
                .HasForeignKey<MedicalHistory>(d => d.DoctorId);



        }
    }
}
