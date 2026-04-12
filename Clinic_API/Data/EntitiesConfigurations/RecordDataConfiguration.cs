using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class RecordDataConfiguration : IEntityTypeConfiguration<RecordDataForPatient>
    {
        public void Configure(EntityTypeBuilder<RecordDataForPatient> builder)
        {
            builder.HasKey(r => r.Id);

            builder.HasOne(r => r.MedicalHistory)
                .WithMany(m => m.RecordsData)
                .HasForeignKey(m => m.MedicalHistoryId);

            builder.Property(r => r.MedicineType)
                  .HasConversion<string>();

        }
    }
}
