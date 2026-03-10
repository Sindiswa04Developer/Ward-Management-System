using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Doctor.Model
{
    public class Instructions
    {
        public int NurseInstructionID { get; set; }
        public string Patient { get; set; }
        public string Nurse { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}
