using Glyder.RobotAPIConnector.Enums;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class CheckDto
    {
        public string Name { get; set; }
        public CheckType CheckType { get; set; }
        public bool Allowed { get; set; }
    }
}
