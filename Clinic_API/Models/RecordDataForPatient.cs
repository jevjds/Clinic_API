using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{

    public enum MedicineType
    {
        Tablets,   
        Syrup,     
        Injection  
    }
    public class RecordDataForPatient
    {
        public int Id { get; set; }

        public string MedicationNames { get; set; } = string.Empty;
        public int MdeicationTimes {  get; set; }
        public MedicineType MedicineType { get; set; }
        public string Symptoms { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public int MedicalHistoryId { get; set; }
        public MedicalHistory? MedicalHistory { get; set; }

    }


}
