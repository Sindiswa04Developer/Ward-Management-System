using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Doctor.Model.Dashboard
{
    public class PrescriptionCalculation
    {
        public int? TotalPrescription {  get; set; }
        public int? TotalInstruction { get; set; }
        public int? PrescriptionForwarded { get; set; }
        public int? TotalVisit { get; set; }

       
    }
}
