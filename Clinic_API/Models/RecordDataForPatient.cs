using System.ComponentModel.DataAnnotations;

namespace Clinic_API.Models
{
    public class RecordDataForPatient
    {
        public int Id { get; set; }

        public string AnalysisPdfPath { get; set; } = string.Empty;// Path Of Pdf for labs
        public string AnalysisImagesPath { get; set; } = string.Empty;// Path of Image For labs 
        public string PrescriptionImagePath { get; set; } = string.Empty; //  path of last prescription

        public string MedicationNames { get; set; } = string.Empty;

        public int MedicalHistoryId { get; set; }
        public MedicalHistory MedicalHistory { get; set; }

    }


}
