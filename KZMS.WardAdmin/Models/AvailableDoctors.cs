using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.WardAdmin.Models
{
    public class AvailableDoctors
    {
        
        public int DoctorID { get; set; }
        public int UserID {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialty { get; set; }

        
        public byte[]? Picture { get; set; }

    }
}
