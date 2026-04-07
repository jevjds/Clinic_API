namespace Clinic_API.Models
{
    public class Patient:User
    {
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;

        public string Address { get; set; } =string.Empty;

       
        public MedicalHistory MedicalHistory { get; set; }


    
        public Booking Booking { get; set; }

     
        public Feedback Feedback { get; set; }

        public int manegerId { get; set; }
        public Maneger Maneger { get; set; }
    }
}
