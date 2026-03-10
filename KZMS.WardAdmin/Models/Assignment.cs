using KZMS.Adminstrator.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.WardAdmin.Models
{
    public class Assignment
    {

        [Key]
        public int AssignmentID { get; set; }

        public Assignment Conditions { get; set; }
        [ForeignKey("Doctors")]
        public int UserID { get; set; }
        public string DoctorName { get; set; }
        public int DoctorID { get; set; }
        public User User { get; set; }
        public string Specialty { get; set; }

    }
}
