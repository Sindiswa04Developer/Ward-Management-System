using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class Wards
    {
        [Key]
        public int WardID { get; set; }
        [Required]
        public string WardName { get; set; }
        [Required]
        public string WardType { get; set; }    
        [Required]
        public int CurrentCapacity { get; set; }

        [Required]
        public int MaximumCapacity { get; set; }
    }
}
