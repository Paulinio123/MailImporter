using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class JobFinishDto
    {
        public string status { get; set; }
        public string failureReason { get; set; }
        public string description { get; set; }
        public byte[] xml { get; set; }
        public int? templateRequestId { get; set; }
        public Guid? templateId { get; set; }
    }
}
