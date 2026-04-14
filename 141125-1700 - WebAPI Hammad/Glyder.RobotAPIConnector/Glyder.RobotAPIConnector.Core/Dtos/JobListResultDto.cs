using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class JobListResultDto
    {
        public int id { get; set; }
        public string name { get; set; }
        public int jobFileId { get; set; }
        public Guid TemplateId { get; set; }
    }
}
