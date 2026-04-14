namespace Glyder.RobotAPIConnector.Dtos
{
    public class AITaskProcessPdfDto
    {
        public string filepath { get; set; }
        public bool header { get; set; }
        public string selections { get; set; }
        public string exclusions { get; set; }
    }
}
