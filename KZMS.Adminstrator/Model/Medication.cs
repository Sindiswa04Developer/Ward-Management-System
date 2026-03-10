using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class Medication
    {
        [Key]
        public int MedicationID { get; set; }
        [Required(ErrorMessage = "Medication Name is required.")]
        public string MedicationName { get; set; }
        [Required(ErrorMessage = "Drug Code is required.")]
        public string DrugCode { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Type is required.")]
        public int CurrentStock { get; set; }
        public string Type { get; set; }

        public int StockReceived {  get; set; }
    }
}
