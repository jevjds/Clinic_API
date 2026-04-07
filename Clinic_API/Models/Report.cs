using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{
    public class Report
    {
        public int Id { get; set; }


        public DateTime ReportDate { get; } = DateTime.Now;// dtae of generating report 

        public DateTime StartRange {  get; set; } // start Range


        public DateTime EndRange { get; set; } // end range 


        public string ReportRange { get; set; } = string.Empty;// daily - weekly - monthly - yearly



        
        public string Type { get; set; } = string.Empty; //  financial, performance, bookings


        public int MangerId { get; set; }

        public Maneger Maneger { get; set; }
    }
}
