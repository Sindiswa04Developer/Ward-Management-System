

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.WardAdmin.Models
{
    public class File
    {

        [Key]
        public int FileID { get; set; }
        [Required]
        public string DateArrived { get; set; }
        [Required]
        public string DateDischarged { get; set; }
        [Required]
      
        public int DoctorID { get; set; }
        public int NurseID { get; set; }
        public int BedID { get; set; }
        public int AdminID { get; set; }
        public int PatientID { get; set; }
    }
}
