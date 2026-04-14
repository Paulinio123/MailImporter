using System;
using System.Xml;

namespace Glyder.Common.Logging.Models
{
    public class SaveLogResult
    {
        public Exception Exception { get; set; }
        public Boolean Success { get; set; }
    }

    public class Log
    {
        public Guid CustomerGuid { get; set; }
        public string Method { get; set; }
        public string Module { get; set; }
        public SeverityLevel SeverityLevel { get; set; }
        public string Message { get; set; }
        public DateTime DateTime { get; set; }
        public string Code { get; set; }
        public XmlDocument Data { get; set; }

        // Optional fields for filtering the logtable
        public string KeyValue1 { get; set; }
        public string KeyValue2 { get; set; }
        public string KeyValue3 { get; set; }
        public string KeyValue4 { get; set; }
        public string KeyValue5 { get; set; }
    }

    public enum SeverityLevel
    {
        Information = 1,
        Debug = 2,
        Error = 3,
        Critical = 4
    }

    public enum DescriptionType
    {
        KeyValue1,
        KeyValue2,
        KeyValue3,
        KeyValue4,
        KeyValue5,
    }
}