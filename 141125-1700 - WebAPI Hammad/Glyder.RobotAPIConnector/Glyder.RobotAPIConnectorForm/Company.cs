using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glyder.RobotAPIConnectorForm
{
    public class JSONResponse
    {
        public string response { get; set; }
        public Company company { get; set; }
    }

    public class Company
    {
        public string Name { get; set; }
        public decimal Rating { get; set; }
    }
}
