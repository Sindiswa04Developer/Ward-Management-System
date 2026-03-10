using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class Allergies
    {
        [Key]
        public int AllergyID { get; set; }
        [Required]
        public string AllergyName { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        public string Symptoms { get; set; }
        [Required]
        public string Treatment { get; set; }
        public int Count { get; set; }
    }
}
