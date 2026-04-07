using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Data { get; set; } = string.Empty;

        public int PatientId { get; set; }

        public Patient Patient { get; set; }
    }
}
