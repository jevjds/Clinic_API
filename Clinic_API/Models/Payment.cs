using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public string Method { get; set; } = string.Empty;

        public decimal DueAmount { get; set; } 

       
        public decimal PaidAmount { get; set; } 

        
        public decimal RemainingAmount { get; set; } 

       
        public DateTime PaymentDate { get; set; }

        
        public Booking? Booking { get; set; }


    }
}
