using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class Register : User
    {
        public string ConfirmPassword { get; set; }
    }
}
