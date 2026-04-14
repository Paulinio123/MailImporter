using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class UserListResultDto
    {
        public int id { get; set; }
        public bool isAdmin { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string username { get; set; }
    }
}
