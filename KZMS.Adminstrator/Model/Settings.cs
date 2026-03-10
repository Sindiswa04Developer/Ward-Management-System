using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class Settings
    {
        public int SettingsID {  get; set; }
        public string BusinessName {  get; set; }
        public string Address { get; set; }
        public string? Phone { get; set; }
        public string Slogan { get; set; }
        public byte[]? Logo { get; set; }
    }
}
