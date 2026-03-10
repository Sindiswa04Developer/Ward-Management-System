using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KZMS.Adminstrator.Model;
using System.Numerics;

namespace KZMS.WardAdmin.Models
{
    public class PatientFolder
    {
        [Key]
        public int PatientFolderID { get; set; }
        public string PatientName { get; set; }
        public string Surname { get; set; }
        public DateTime AdmissionTime { get; set; }
        [ForeignKey("MedicationId")]
        public int MedicationID { get; set; }
        public string MedicationName { get; set; }
        public Medication Medications { get; set; }

        [ForeignKey("AllergyID")]
        public int AllergyID { get; set; }
        public string AllergyName { get; set; }
        public Allergies Allergy { get; set; }

        [ForeignKey("Conditions")]
        public int ConditionID { get; set; }
        public string ConditionName { get; set; }

        public Assignment Conditions { get; set; }
        [ForeignKey("Doctors")]
        public int UserID { get; set; }
        public string FirstNane { get; set; }
        public String LastName {  get; set; }
        public int DoctorID { get; set; }
        public User Doctors { get; set; }
        //public int DoctorID { get; set; }
        //public Doctor Doctor { get; set; }
        public string AdmissionStatus { get; set; }
        public PatientFolder patientFolder { get; set; }


    }
}
