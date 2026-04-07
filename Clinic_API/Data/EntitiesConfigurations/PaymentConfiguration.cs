using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);


            builder.HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Booking>(p => p.PaymentId);


        }
    }
}
