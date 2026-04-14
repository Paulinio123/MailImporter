using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class TemplateRequestListResultDto
    {
        public int id { get; set; }
        public int jobId { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public int fileId { get; set; }
        public string fileName { get; set; }
    }
}
