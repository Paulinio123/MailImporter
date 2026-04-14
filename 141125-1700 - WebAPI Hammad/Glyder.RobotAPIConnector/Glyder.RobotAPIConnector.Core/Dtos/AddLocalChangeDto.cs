using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class AddLocalChangeDto
    {
        public Guid LocalID { get; set; }

        /// <summary>
        /// The table that was changed
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// The type of change being done.
        /// Accepted values: 0 (New), 1 (Updated), 2 (Deleted)
        /// </summary>
        public int ChangeType { get; set; }

        public string Data { get; set; }
    }
}
