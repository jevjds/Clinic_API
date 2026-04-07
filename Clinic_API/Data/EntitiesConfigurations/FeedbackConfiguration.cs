using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
    {
        public void Configure(EntityTypeBuilder<Feedback> builder)
        {

            builder.HasKey(f => f.Id);

            builder.HasOne(f => f.Patient)
                .WithOne(p => p.Feedback)
                .HasForeignKey<Feedback>(f => f.PatientId);
                



        }
    }
}
