namespace Clinic_API.Models
{
    public class Staff :User
    {
        public string WorkShift { get; set; }=string.Empty;
        public decimal Salary { get; set; }
        public double WorkingDays { get; set; }
    }
}
