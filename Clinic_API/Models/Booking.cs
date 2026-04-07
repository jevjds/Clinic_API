using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;


        public int PaymentId { get; set; }
        public Payment? Payment { get; set; }
        
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

       

    }
}
