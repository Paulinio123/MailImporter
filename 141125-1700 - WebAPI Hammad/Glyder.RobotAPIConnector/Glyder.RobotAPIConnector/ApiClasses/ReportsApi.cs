using Glyder.RobotAPIConnector.Config;
using Glyder.RobotAPIConnector.Dtos;
using Glyder.RobotAPIConnector.Helpers;
using Newtonsoft.Json;
using RestSharp;
using System;

namespace Glyder.RobotAPIConnector.ApiClasses
{
    public class ReportsApi
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="runtimeConfig"></param>
        public ReportsApi(RuntimeConfig runtimeConfig)
        {
            _runtimeConfig = runtimeConfig;
        }

        /// <summary>
        /// Get the list of reports available to user
        /// </summary>
        /// <returns></returns>
        public RestResponse GetList()
        {
            // Create the request
            var request = new RestRequest("api/Report/ReportList", Method.Get);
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
        /// Get a report by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public RestResponse GetByID(GetReportDto requestData)
        {
            // Serialize the updated request data for sending it to the WebAPI
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request
            var request = new RestRequest($"api/Report/GetReport", Method.Post);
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
