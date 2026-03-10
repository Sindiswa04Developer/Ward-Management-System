using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SisterNurse.Models
{
    public class RecordVitals
    {

        [Key]
        public int vitalID { get; set; }
        [Required]
        public int patientID { get; set; }
        [Required]
        public int nurseID { get; set; }
        [Required]
        public int weight { get; set; }
        [Required]

        public int bloodPressure { get; set; }
        [Required]

        public int heartRate { get; set; }
        [Required]
        public int sugarLevels { get; set; }
        [Required]

        public int temperature { get; set; }
        [Required]
        public string painDegree { get; set; }    
    }
}
