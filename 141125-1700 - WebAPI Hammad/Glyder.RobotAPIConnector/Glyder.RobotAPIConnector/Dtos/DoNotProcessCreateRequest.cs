using System;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class DoNotProcessCreateRequest
    {
        public int TemplateRequestId { get; set; }
        public string ClassificationId { get; set; } = null;
    }
}
