namespace Glyder.RobotAPIConnector.Dtos
{
    public class JobListProcessedDto
    {
        /// <summary>
        /// ID of the Invoice Processor API
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ID of the job in Invoice Processor API
        /// </summary>
        public int JobId { get; set; }

        /// <summary>
        /// Base64 encoded xml
        /// </summary>
        public string Base64EncodedXml { get; set; }

        /// <summary>
        /// Filename without path or extension
        /// </summary>
        public string OriginalFileName { get; set; }

        /// <summary>
        /// Original xml (Base64 decoded Base64EncodedXml)
        /// </summary>
        public string OriginalXml { get; set; }

        /// <summary>
        /// Original pdf (as sent to Invoice Processor API)
        /// </summary>
        public byte[] OriginalPdf { get; set; }

        /// <summary>
        /// SaveFolder, as set for the mailbox where the pdf came from
        /// </summary>
        public string SaveFolder { get; set; }

        /// <summary>
        /// FileName without extension for local disk saving/loading. FileName is current date/time, formatted as yyyyMMddHHmmssffff + attachment counter.
        /// </summary>
        public string SaveFileName { get; set; }
    }
}