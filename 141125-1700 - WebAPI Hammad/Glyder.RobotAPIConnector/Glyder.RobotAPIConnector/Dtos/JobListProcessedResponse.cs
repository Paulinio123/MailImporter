namespace Glyder.RobotAPIConnector.Dtos
{
    /// <summary>
    /// Result DTO for Invoice Processor API v1, GET method /api/Job/list-processed
    /// </summary>
    public class JobListProcessedResponse
    {
        public int Id { get; set; }

        /// <summary>
        /// ID of the job in Invoice Processor API
        /// </summary>
        public int JobId { get; set; }

        /// <summary>
        /// Base64 encoded xml
        /// </summary>
        public string Xml { get; set; }

        /// <summary>
        /// Filename without path or extension
        /// </summary>
        public string FileName { get; set; }
    }
}
