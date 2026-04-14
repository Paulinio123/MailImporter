namespace Glyder.RobotAPIConnector.Dtos
{
    public class AITaskProcessPdfDto
    {
        public byte[] bytes { get; set; }
        public string fileName { get; set; }
        //public string filepath { get; set; }
        public bool header { get; set; }
        public int headerLines { get; set; }
        public string selections { get; set; }
        public string exclusions { get; set; }
        public string model { get; set; } // Available models: pps / lbl
        public string table_merge { get; set; }
    }
}
