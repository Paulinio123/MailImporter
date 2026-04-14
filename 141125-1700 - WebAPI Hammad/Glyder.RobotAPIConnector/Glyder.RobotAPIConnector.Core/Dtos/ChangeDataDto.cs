using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class ChangeDataDto
    {
        public int Id { get; set; }
        public Dictionary<string, object> Data { get; set; }
    }
}
