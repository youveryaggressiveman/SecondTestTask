using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace db_proj.Model
{
    public class CustomIpInfo
    {
        public string CountryCode { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string? StateCode { get; set; }

        public string? State { get; set; }
    }
}
