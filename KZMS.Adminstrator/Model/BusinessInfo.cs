using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class BusinessInfo
    {
        public int BusinessID { get; set; }
        public string BusinessName {  get; set; }
        public string About {  get; set; }
        public string Service {  get; set; }
        public int Employees {  get; set; }    

    }

}
