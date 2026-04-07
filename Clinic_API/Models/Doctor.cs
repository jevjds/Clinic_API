using Microsoft.AspNetCore.Mvc.Routing;

namespace Clinic_API.Models
{
    public class Doctor : Staff
    {
        public  int Id { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;

      
        public Schedule Schedule { get; set; }

       
        public MedicalHistory MedicalHistory { get; set; }
    }
}
