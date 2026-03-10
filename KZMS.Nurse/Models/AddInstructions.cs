using KZMS.Adminstrator.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Nurse.Models
{
    public class AddInstructions
    {
        //check with the new database if it matches
        [Key]
        public int NurseInstructionID { get; set; }
        [Required]
        public int patientID { get; set; }
        [Required]

        public int nurseID { get; set; }
        [Required]

        public DateTime date { get; set; }
        [Required]

        public string description { get; set; }
		[Required]
        public string PatientName { get; set; }
        [Required]
        public string Nurse { get; set; }



    }
}
