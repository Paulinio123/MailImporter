using Glyder.RobotAPIConnector.Config;
using Glyder.RobotAPIConnector.Dtos;
using Glyder.RobotAPIConnector.Helpers;
using Newtonsoft.Json;
using RestSharp;
using System;

namespace Glyder.RobotAPIConnector.ApiClasses
{
    public class ChecksApi
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="runtimeConfig"></param>
        public ChecksApi(RuntimeConfig runtimeConfig)
        {
            _runtimeConfig = runtimeConfig;
        }

        /// <summary>
        /// Returns the value of a specific setting for a company
        /// </summary>
        /// <param name="requestData">A CheckDto object with settings. Pass Name for company name, and CheckType for the desired setting.</param>
        /// <returns></returns>
        public RestResponse GetIsAllowed(CheckDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request
            var request = new RestRequest("api/Check/GetIsAllowed", Method.Post);
            request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.AddHeader("Accept", "application/json");
            request.AddParameter("application/json", json, ParameterType.RequestBody);
            request.RequestFormat = DataFormat.Json;

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }

        /// <summary>
        /// Sets the value of a specific setting for a company
        /// </summary>
        /// <param name="requestData">A CheckDto object with settings. Pass Name for company name, CheckType for the desired setting, and Allowed set to true or false.</param>
        /// <returns></returns>
        public RestResponse SetIsAllowed(CheckDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request
            var request = new RestRequest("api/Check/SetIsAllowed", Method.Post);
            request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.AddHeader("Accept", "application/json");
            request.AddParameter("application/json", json, ParameterType.RequestBody);
            request.RequestFormat = DataFormat.Json;

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }

        /// <summary>
        /// Get a list of companies with their settings
        /// </summary>
        /// <returns></returns>
        public RestResponse GetListAll()
        {
            // Create the request
            var request = new RestRequest("api/Check/ListAll", Method.Get);
            request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.AddHeader("Accept", "application/json");
            request.RequestFormat = DataFormat.Json;

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }

        /// <summary>
        /// Get a list of companies that are allowed for specified CheckType setting in requestData
        /// </summary>
        /// <param name="requestData">A CheckDto object with settings. Pass CheckType to get all companies having the setting set to true.</param>
        /// <returns></returns>
        public RestResponse GetListAllowed(CheckDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request
            var request = new RestRequest("api/Check/ListAllowed", Method.Post);
            request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.AddHeader("Accept", "application/json");
            request.AddParameter("application/json", json, ParameterType.RequestBody);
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
