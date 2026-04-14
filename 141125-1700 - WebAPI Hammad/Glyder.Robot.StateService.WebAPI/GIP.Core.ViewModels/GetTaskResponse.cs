using System;

namespace GIP.Core.ViewModels
{
    public class GetTaskResponse
    {
        public int Id { get; set; }

        public int TaskNumber { get; set; }

        public byte[] PDF { get; set; }

        public string FileName { get; set; }

        public string ClassificationID { get; set; }

        public int ProcessID { get; set; }

        public bool Text { get; set; }

        public bool OCR { get; set; }

        public bool Done { get; set; }

        public bool Success { get; set; }

        public DateTime? StartDateTime { get; set; }

        public DateTime? EndDateTime { get; set; }

        public string Xml { get; set; }

        public Guid CustomerID { get; set; }

        public string EmailAddress { get; set; }

        public bool CreateCustomXml { get; set; }

        public string CustomXml { get; set; }
    
    }
}
