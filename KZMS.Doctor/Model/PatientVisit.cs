using KZMS.WardAdmin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Doctor.Model
{
    public class PatientVisit
    {
        public Visit Visit {  get; set; }
        public Patient Patient { get; set; }
        public IEnumerable<AllPatientVisit> visits { get; set; }
    }
}
