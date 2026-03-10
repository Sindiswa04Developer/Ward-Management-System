using KZMS.Adminstrator.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.WardAdmin.Models
{
    public class Bed
    {
        [Key]
        public int BedID { get; set; }
        public string Status { get; set; }
        [ForeignKey("WardID")]
        public int WardID { get; set; }
        public string WardName { get; set; }
        public Wards Wards { get; set; }

    }
}
