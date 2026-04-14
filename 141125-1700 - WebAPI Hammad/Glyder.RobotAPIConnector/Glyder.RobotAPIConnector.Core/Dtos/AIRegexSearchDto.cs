namespace Glyder.RobotAPIConnector.Dtos
{
    public class AIRegexSearchDto
    {
        public byte[]? Bytes{ get; set; }  // To be replaced by FileReference
        public string? FileName { get; set; }

        public List<NameValuePair> RegexList { get; set; } = new List<NameValuePair>();
        public string? RegexString { get; set; }
    }
}
