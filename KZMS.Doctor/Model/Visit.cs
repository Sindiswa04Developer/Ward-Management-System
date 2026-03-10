using KZMS.WardAdmin.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Patient = KZMS.WardAdmin.Models.Patient;

namespace KZMS.Doctor.Model
{
    public class Visit
    {
        [Key]
        public int VisitID { get; set; }
        [Required]
        public int PatientID { get; set; }
        [Required]
        public DateTime Date { get; set; }

    }
}
