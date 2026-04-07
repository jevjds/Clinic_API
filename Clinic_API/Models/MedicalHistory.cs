namespace Clinic_API.Models
{
    public class MedicalHistory
    {
        public int Id { get; set; }

       

        public ICollection<RecordDataForPatient> RecordsData { get; set; } = new List<RecordDataForPatient>();


        public int PatientId { get; set; }

        public Patient Patient { get; set; }

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; }


    }
}
