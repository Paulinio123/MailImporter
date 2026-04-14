using Glyder.RobotAPIConnector.Config;
using RestSharp;

namespace Glyder.RobotAPIConnector.ApiClasses
{
    public class CertificateApi
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="runtimeConfig"></param>
        public CertificateApi(RuntimeConfig runtimeConfig)
        {
            _runtimeConfig = runtimeConfig;
        }

        /// <summary>
        /// Gets the certificate for specified email address
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public RestResponse GetByEmailAddress(string email)
        {
            // Create the request
            var request = new RestRequest($"api/Certificate", Method.Get);
            request.AddHeader("Accept", "application/json");
            request.AddParameter("email", email);
            request.RequestFormat = DataFormat.Json;

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }
    }
}
