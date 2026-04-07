using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{
    public enum WeekDay
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }
    public class Schedule
    {
        public int Id { get; set; }

         
        public WeekDay Day { get; set; } 

        public TimeSpan StartTime { get; set; }

        
        public TimeSpan EndTime { get; set; }

      
        public TimeSpan SlotDuration { get; set; }


        // doctor 

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
