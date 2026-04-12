using Clinic_API.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Clinic_API.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options) { }

        public DbSet<Booking> Bookings { get; set; }
      
        public DbSet<Feedback> Feedbacks { get; set; }
        
        public DbSet<MedicalHistory> MedicalHistories { get; set; }
       
        public DbSet<Payment> Payments { get; set; }
       
      
        public DbSet<User> Users { get; set; }
        public DbSet<RecordDataForPatient> RecordsDataForPatient { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Schedule> Schedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }


    }
}
