using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Doctor.Model
{
    public class AllPrescriptions
    {
        public int PrescriptionID { get; set; }
        public string PatientName { get; set; }
        public string ScriptManager {  get; set; }
        public string MedicationName { get; set; }
        public string Description { get; set; }
        public string Doctor { get; set; }
        public DateTime Date {  get; set; }
    }
}
