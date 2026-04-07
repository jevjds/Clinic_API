using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class MedicalHistoryConfiguration : IEntityTypeConfiguration<MedicalHistory>
    {
        public void Configure(EntityTypeBuilder<MedicalHistory> builder)
        {
            builder.HasKey(m => m.Id);

            builder.HasOne(m => m.Patient)
                .WithOne(p => p.MedicalHistory)
                .HasForeignKey<MedicalHistory>(m => m.PatientId);

            builder.HasOne(m=>m.Doctor)
                .WithOne(d=>d.MedicalHistory)
                .HasForeignKey<MedicalHistory>(d => d.DoctorId);
        }
    }
}
