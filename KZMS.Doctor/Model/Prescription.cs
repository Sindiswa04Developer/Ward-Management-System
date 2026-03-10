using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KZMS.WardAdmin.Models;

using KZMS.Adminstrator.Model;
using Patient = KZMS.WardAdmin.Models.Patient;

namespace KZMS.Doctor.Model
{
    public class Prescription
    {
        [Key]
        public int PrescriptionID { get; set; }
        [Required]
        public int PatientID { get; set; }
    
        [Required]

        public int ScriptManagerID { get; set; }
        [Required]
        public int MedicationID { get; set; }
   
        [Required]
        public string Description { get; set; }
 
        [Required]
        public int DoctorID { get; set; }
    
        [Required]
        public DateTime Date { get; set; }
        
      


    }
}
