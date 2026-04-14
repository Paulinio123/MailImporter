using Glyder.RobotAPIConnector.Config;
using Glyder.RobotAPIConnector.Dtos;
using Glyder.RobotAPIConnector.Helpers;
using Newtonsoft.Json;
using RestSharp;
using System;

namespace Glyder.RobotAPIConnector.ApiClasses
{
    public class UsersApi
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="runtimeConfig"></param>
        public UsersApi(RuntimeConfig runtimeConfig)
        {
            _runtimeConfig = runtimeConfig;
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse Create(UserDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
            var request = new RestRequest("api/Users/Register", Method.Post);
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
        /// Changes the password of a user
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse ChangePassword(UserDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
            var request = new RestRequest("api/Users/changepassword", Method.Post);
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
        /// Authenticates a user
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse Authenticate(UserDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
            var request = new RestRequest("api/Users/Authenticate", Method.Post);
            request.AddHeader("Accept", "application/json");
            request.AddParameter("application/json", json, ParameterType.RequestBody);
            request.RequestFormat = DataFormat.Json;

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            if (response == null)
            {
                LogHelper logHelper = new LogHelper(Guid.Empty);
                string errorMessage = $@"Login returned status OK, but no response. {Environment.NewLine}
Api url: {_runtimeConfig.ApiUrl}, Username: {requestData.username}, response: {response}. {Environment.NewLine}
See next authentication error for stacktrace.";
                logHelper.WriteToLog(errorMessage, "Authenticate", Common.Logging.Models.SeverityLevel.Error);
            }

            // Save the authentication token if returned
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                JobAuthenticateDto authDto = JsonConvert.DeserializeObject<JobAuthenticateDto>(response.Content);
                _runtimeConfig.AuthToken = authDto.token;
            }
            else
            {
                _runtimeConfig.AuthToken = "";
            }

            // Return the result
            return response;
        }

        /// <summary>
        /// Get a list of Users
        /// </summary>
        /// <returns></returns>
        public RestResponse GetList()
        {
            // Create the request
            var request = new RestRequest("api/Users", Method.Get);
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
        /// Get a User by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public RestResponse GetByID(int id)
        {
            // Create the request
            var request = new RestRequest($"api/Users/{id}", Method.Get);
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
    }
}
