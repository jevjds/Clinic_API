namespace Clinic_API.Models
{
    public class Maneger :User
    {
        public int Id { get; set; } 

      

        public ICollection<Report> Reports { get; set; } = new List<Report>(); // 1 to m


        
        public ICollection<Patient> Patients { get; set; } = new List<Patient>();// 1 to m


    }
}
