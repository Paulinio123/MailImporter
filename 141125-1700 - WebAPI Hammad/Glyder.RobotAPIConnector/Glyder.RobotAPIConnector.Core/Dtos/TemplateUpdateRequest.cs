using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class TemplateUpdateRequest
    {
        public Guid TemplateId { get; set; }
        public string Name { get; set; }
        public string ClassificationId { get; set; } = null;
        public string Data { get; set; }
    }
}
