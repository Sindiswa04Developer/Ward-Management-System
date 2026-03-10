using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SisterNurse.Models
{
    public class Patient
    {

        [Key]
        public int patientID { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]

        public string lastName { get; set; }
    }
}
