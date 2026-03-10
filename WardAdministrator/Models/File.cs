using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WardAdministrator.Models
{
    public class File
    {
        [Key]
        public int FileID { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public DateTime AdmissionTime { get; set; }
        public int DoctorID { get; set; }
        public int NurseID { get; set; }
        public int BedID { get; set; }
        public int AdminID { get; set; }
        public int PatientID { get; set; }
    }
}
