using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class WardCapacity
    {
        public string WardType { get; set; }
        public int TotalCurrentCapacity { get; set; }
        public int TotalMaximumCapacity { get; set; }
        public decimal PercentageCapacity => (decimal)TotalCurrentCapacity / TotalMaximumCapacity * 100;
    }
}
