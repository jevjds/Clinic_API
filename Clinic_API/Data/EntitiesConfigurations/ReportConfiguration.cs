using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.HasKey(r => r.Id);

            builder.HasOne(r => r.Maneger)
                .WithMany(m => m.Reports)
                .HasForeignKey(m => m.MangerId);
        }
    }
}
