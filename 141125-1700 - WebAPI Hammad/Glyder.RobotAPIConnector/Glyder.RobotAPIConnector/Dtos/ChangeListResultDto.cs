using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class ChangeListResultDto
    {
        /// <summary>
        /// ChangeId
        /// </summary>
        public int Id { get; set; }

        public string TableName { get; set; }

        /// <summary>
        /// "CentralID"
        /// </summary>
        public string KeyColumn { get; set; }

        public string KeyValue { get; set; }

        public DateTime Timestamp { get; set; }

        public int ChangeType { get; set; }

        /// <summary>
        /// Unique identifier for a library environment, with first 4 characters to identify the library environment and the rest unique for the change
        /// </summary>
        public Guid LocalID { get; set; }
    }
}
