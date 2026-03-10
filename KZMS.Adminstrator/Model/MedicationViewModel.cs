using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class MedicationViewModel
    {
        [Key]
        public int MedicationID { get; set; }
        public int CurrentStock { get; set; }
        public string Type { get; set; }

        public int StockReceived { get; set; }

        public double Percentage {  get; set; }
    }
}
