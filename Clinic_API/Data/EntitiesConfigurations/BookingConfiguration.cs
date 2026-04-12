using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(b => b.Id);//pk

          

            builder.Property(b => b.Status)
                   .IsRequired();

            builder.HasOne(b => b.Payment)
                   .WithOne(p => p.Booking)
                   .HasForeignKey<Booking>(b => b.PaymentId);// FK


           
                  
        }
    }
}
