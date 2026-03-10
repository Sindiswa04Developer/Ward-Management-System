using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.SCRIPTMANAGER.Model
{
    public class Delivery
    {
        [Key]
        public int DeliveryID { get; set; }
        [Required]

        public int MedicationID {  get; set; }

        public int ScriptManagerID { get; set; }
        public int WardID { get; set; }
       public string Medication { get; set; }

        public string Ward { get; set; }
        [Required]
        public int Quantity { get; set; }
        public string ScriptManager { get; set; }
        
        [Required]
        public DateTime Date { get; set; }   
    }
}
