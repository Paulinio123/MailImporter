using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class TemplateCreateRequest
    {
        public Guid TemplateId { get; set; }
        public string Name { get; set; }
        public string ClassificationId { get; set; } = null;
        public string Data { get; set; }
    }
}
