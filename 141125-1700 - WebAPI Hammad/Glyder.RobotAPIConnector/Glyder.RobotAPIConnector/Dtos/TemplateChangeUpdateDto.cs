using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class TemplateChangeUpdateDto
    {
        public Guid templateId { get; set; }
        public string changeType { get; set; }
    }
}
