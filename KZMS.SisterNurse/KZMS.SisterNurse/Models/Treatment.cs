using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SisterNurse.Models
{
    public class Treatment
    {

        [Key]
        public int treatmentID { get; set; }
        [Required]
        public int userID { get; set; }
        [Required]
        public int patientID { get; set; }
        [Required]
        public int medicationID { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}
