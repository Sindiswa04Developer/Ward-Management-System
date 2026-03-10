using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.STOCKMANAGER.Models
{
    public class ConsumablesViewModel
    {
        [Key]
        public int ConsumablesID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int CurrentStock { get; set; }

        public int StockReceived { get; set; }
        public double Percentage { get; set; }
    }
}
