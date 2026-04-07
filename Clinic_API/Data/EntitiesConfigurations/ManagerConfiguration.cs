using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class ManagerConfiguration : IEntityTypeConfiguration<Maneger>
    {
        public void Configure(EntityTypeBuilder<Maneger> builder)
        {
            builder.HasKey(m => m.Id);


            builder.HasMany(m => m.Reports)
              .WithOne(r => r.Maneger)
              .HasForeignKey(r => r.MangerId);

            builder.HasMany(m => m.Patients)
                .WithOne(p => p.Maneger)
                .HasForeignKey(p => p.manegerId);

        }
    }
}
