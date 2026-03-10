using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SCRIPTMANAGER.Model
{
    public class Prescription
    {
        [Key]
        public int PrescriptionID { get; set; }
        [Required]
        public string PatientName { get; set; }
        [Required]
        public string Medication { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Doctor { get; set; }
        [Required]
        public string Status{ get; set; }    

        public DateTime DateProcessed { get; set; }

        public int ApprovedCount { get; set; }
        public int DeclinedCount { get; set; }

        public double ApprovedPercentage { get; set; }

        public double DeclinedPercentage { get; set; }

    }
}
