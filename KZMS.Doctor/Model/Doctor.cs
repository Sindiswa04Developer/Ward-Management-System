using KZMS.Adminstrator.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Doctor.Model
{
    public class Doctor
    {
        [Key]
        public int DoctorID { get; set; }
        [Required]
        public int UserID { get; set; }
        public User User { get; set; }
        
    }
}
