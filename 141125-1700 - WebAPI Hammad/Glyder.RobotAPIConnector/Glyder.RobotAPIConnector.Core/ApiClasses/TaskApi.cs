using Glyder.RobotAPIConnector.Config;
using Glyder.RobotAPIConnector.Dtos;
using Newtonsoft.Json;
using RestSharp;

namespace Glyder.RobotAPIConnector.ApiClasses
{
    public class TaskApi
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="runtimeConfig"></param>
        public TaskApi(RuntimeConfig runtimeConfig)
        {
            _runtimeConfig = runtimeConfig;
        }

        /// <summary>
        /// Add a Task
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse AddTask(TaskAddDto requestData)
        {
            // Deserialize CustomerSpecific using anonymous type
            var definition = new
            {
                CustomerSpecific = new
                {
                    CustomXmlFormat = "", // DICO-INV004, UBL, ...
                }
            };

            var customerSpecificObj = JsonConvert.DeserializeAnonymousType(requestData.CustomerSpecific, definition);
            var customerSpecific = customerSpecificObj.CustomerSpecific;

            // update requestData with setting for CreateCustomXml
            requestData.CreateCustomXml = !string.IsNullOrEmpty(customerSpecific.CustomXmlFormat);

            // Serialize the updated request data for sending it to the WebAPI
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
            var request = new RestRequest("api/Task/AddTask/", Method.Post);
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

        public RestResponse CheckHash(TaskCheckFileHashDto requestData)
        {
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
            var request = new RestRequest("api/Task/CheckHash/", Method.Post);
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
        /// Get a Task by Id
        /// </summary>
        /// <returns></returns>
        public RestResponse GetById(int taskId)
        {
            // Create the request
            var request = new RestRequest($"api/Task/{taskId}", Method.Get);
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
        /// Get a (partial) Task by Id
        /// </summary>
        /// <returns></returns>
        public RestResponse GetByIdSimple(int taskId)
        {
            // Create the request
            var request = new RestRequest($"api/Task/{taskId}/simple", Method.Get);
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
        /// Get Task result xml by TaskId. If result xml is a custom xml, then the robot xml will be returned as well.
        /// </summary>
        /// <returns></returns>
        public RestResponse GetTaskResultXml(int taskId)
        {
            // Create the request
            var request = new RestRequest($"api/Task/{taskId}/resultxml", Method.Get);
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
        /// Get Task xml by TaskId
        /// </summary>
        /// <returns></returns>
        public RestResponse GetTaskXml(int taskId)
        {
            // Create the request
            var request = new RestRequest($"api/Task/{taskId}/xml", Method.Get);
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
        /// Get Task internal xml by TaskId
        /// </summary>
        /// <returns></returns>
        public RestResponse GetTaskInternalXml(int taskId)
        {
            // Create the request
            var request = new RestRequest($"api/Task/{taskId}/internalxml", Method.Get);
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
        /// Mark a task as retrieved by client
        /// </summary>
        /// <param name="TaskId"></param>
        /// <returns></returns>
        public RestResponse SetAsRetrievedByClient(int TaskId)
        {
            // Create the request
            var request = new RestRequest($"api/Task/{TaskId}/retrieved", Method.Post);
            request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.AddHeader("Accept", "application/json");
            request.AddParameter("taskId", TaskId);
            request.RequestFormat = DataFormat.Json;

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }

        /// <summary>
        /// Get a list of open Tasks
        /// </summary>
        /// <returns></returns>
        public RestResponse GetListOpen()
        {
            // Create the request
            var request = new RestRequest($"api/Task/list-open/", Method.Get);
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
        /// Get a list of finished Tasks
        /// </summary>
        /// <returns></returns>
        public RestResponse GetListFinished()
        {
            // Create the request
            var request = new RestRequest($"api/Task/list-finished/", Method.Get);
            request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.AddHeader("Accept", "application/json");
            request.RequestFormat = DataFormat.Json;
            request.Timeout = TimeSpan.FromMilliseconds(-1);

            // Create the client
            var options = new RestClientOptions
            {
                BaseUrl = new Uri(_runtimeConfig.ApiUrl),
                Timeout = TimeSpan.FromMilliseconds(-1)
            };
            var client = new RestClient(options);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }

        /// <summary>
        /// Delete a Task
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="Status"></param>
        /// <returns></returns>
        public RestResponse Delete(int taskId)
        {
            // Create the request
            var request = new RestRequest($"api/Task/{taskId}", Method.Delete);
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
