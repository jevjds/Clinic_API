namespace Clinic_API.Models
{
    public class MedicalHistory
    {
        public int Id { get; set; }

       

        public ICollection<RecordDataForPatient> RecordsData { get; set; } = new List<RecordDataForPatient>();


       


    }
}
