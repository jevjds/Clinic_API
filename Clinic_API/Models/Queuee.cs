using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{
    public class Queuee
    {
        public  int Id { get; set; }
        public int CurrentPosition { get; set; } 

    
        public int MaxNumber { get; set; } 

       
        public int WaitingPatients { get; set; } 

       
        public TimeSpan EstimatedWaitingTime { get; set; }


      

       
    }
}
