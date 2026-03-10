using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SisterNurse.Models
{
    public class Medications
    {

        [Key]
        public int medicationID { get; set; }
        [Required]
        public string medicationName { get; set; }
        [Required]
        public string drugCode { get; set; }
        [Required]
        public string description { get; set; }
        [Required]
        public int nurseID { get; set; }
        [Required]
        public int sisterID { get; set; }

    }
}
