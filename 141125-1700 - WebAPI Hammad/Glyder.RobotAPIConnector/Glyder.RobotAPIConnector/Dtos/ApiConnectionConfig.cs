namespace Glyder.RobotAPIConnector.Dtos
{
    /// <summary>
    /// DTO with necessary fields for connection to the Glyder Invoice Processor API.
    /// Meant for applications that use Glyder.RobotAPIConnector.
    /// </summary>
    public class ApiConnectionConfig
    {
        public string Type { get; set; } // Used when there are multiple ApiConnectionConfig in a configuration
        public string Url { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
