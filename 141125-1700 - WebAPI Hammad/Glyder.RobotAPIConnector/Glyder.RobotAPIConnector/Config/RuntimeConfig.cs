namespace Glyder.RobotAPIConnector.Config
{
    public class RuntimeConfig
    {
        /// <summary>
        /// URL of the API
        /// </summary>
        public string ApiUrl { get; set; }

        /// <summary>
        /// Bearer token for accessing protected resources.
        /// See https://swagger.io/docs/specification/authentication/bearer-authentication/ for more information
        /// </summary>
        public string AuthToken { get; set; }
    }
}
