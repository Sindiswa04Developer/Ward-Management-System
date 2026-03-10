using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SisterNurse.Models
{
    public class AddInstructions
    {
        [Key]
        public int instructionID { get; set; }
        [Required]
        public int patientID { get; set; }
        [Required]

        public int nurseID { get; set; }
        [Required]

        public DateTime date { get; set; }
        [Required]

        public string description { get; set; }
    }
}
