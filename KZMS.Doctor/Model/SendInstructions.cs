using KZMS.Adminstrator.Model;
using KZMS.WardAdmin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Doctor.Model
{
    public class SendInstructions
    {
        public NurseInstructions NurseInstructions { get; set; }
        public Patient Patient { get; set; }
        public User User { get; set; }
        public IEnumerable<Instructions> instructions { get; set; }
    }
}
