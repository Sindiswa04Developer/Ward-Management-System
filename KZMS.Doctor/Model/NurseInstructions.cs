using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KZMS.Adminstrator.Model;
using Patient = KZMS.WardAdmin.Models.Patient;

namespace KZMS.Doctor.Model
{
    public class NurseInstructions
    {

        [Key]
        public int NurseInstructionID { get; set; }
       
        [Required]
        public int PatientID { get; set; }
      
        [Required]
        public int NurseID { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Description { get; set; }
    }
}
