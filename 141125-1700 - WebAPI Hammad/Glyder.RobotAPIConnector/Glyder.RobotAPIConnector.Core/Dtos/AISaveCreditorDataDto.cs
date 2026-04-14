namespace Glyder.RobotAPIConnector.Dtos
{
    public class AISaveCreditorDataDto
    {
        public byte[] file { get; set; } // Takes precedence over filepath
        public string filename { get; set; }
        public string filepath { get; set; }
        public string company { get; set; }
        public string selections { get; set; }
        public string exclusions { get; set; }
    }
}
