using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_API.Data.EntitiesConfigurations
{
    public class QueueConfiguration : IEntityTypeConfiguration<Queuee>
    {
        public void Configure(EntityTypeBuilder<Queuee> builder)
        {
            builder.HasKey(q => q.Id);


        }
    }
}
