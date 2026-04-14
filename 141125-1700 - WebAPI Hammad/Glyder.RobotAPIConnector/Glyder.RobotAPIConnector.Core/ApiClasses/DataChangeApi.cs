using Glyder.RobotAPIConnector.Config;
using Glyder.RobotAPIConnector.Dtos;
using Newtonsoft.Json;
using RestSharp;

namespace Glyder.RobotAPIConnector.ApiClasses
{
    public class DataChangeApi
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="runtimeConfig"></param>
        public DataChangeApi(RuntimeConfig runtimeConfig)
        {
            _runtimeConfig = runtimeConfig;
        }

        /// <summary>
        /// Get a list of all Change records starting from changeId
        /// </summary>
        /// <param name="changeId"></param>
        /// <returns></returns>
        public RestResponse GetList(int changeId)
        {
            // Create the request
            var request = new RestRequest($"/api/DataChange", Method.Get);
            request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.AddHeader("Accept", "application/json");
            request.AddParameter("changeId", changeId);
            request.RequestFormat = DataFormat.Json;

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }

        /// <summary>
        /// Updates a Change record, or creates a Change record if it does not exist yet
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse Update(ChangeUpdateDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request
            var request = new RestRequest($"/api/DataChange", Method.Put);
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
        /// Creates a Change record with status New
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse CreateNew(ChangeCreateDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request
            var request = new RestRequest($"/api/DataChange", Method.Post);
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

        public RestResponse AddLocalChange(AddLocalChangeDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request
            var request = new RestRequest($"/api/DataChange/Local", Method.Post);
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
        /// Gets a Change record by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public RestResponse GetById(int id)
        {
            // Create the request
            var request = new RestRequest($"/api/DataChange/{id}", Method.Get);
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

        public RestResponse GetDataByChangeId(int id)
        {
            // Create the request
            var request = new RestRequest($"/api/DataChange/{id}/Data", Method.Get);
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
