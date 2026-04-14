using Glyder.RobotAPIConnector.Enums;
using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    /// <summary>
    /// Result DTO for Invoice Processor API v1, GET method /api/Job
    /// </summary>
    public class JobCreateResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int JobFileId { get; set; }

        public DateTime CreatedDate { get; set; }

        public JobStatus Status { get; set; }
    }
}
