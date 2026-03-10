using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Doctor.Model
{
    public class AllPatientVisit
    {
        public int VisitID { get; set; }
        public string PatientName {get;set;}
        public DateTime Date { get;set;}
    }
}
