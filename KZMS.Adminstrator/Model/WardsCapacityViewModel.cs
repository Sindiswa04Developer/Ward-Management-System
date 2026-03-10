using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class WardsCapacityViewModel
    {
        public int WardID { get; set; }

        public string WardType { get; set; }
        public int CurrentCapacity { get; set; }
        public int MaximumCapacity { get; set; }
        public double Percentage { get; set; }
    }
}
