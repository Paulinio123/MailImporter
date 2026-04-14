using Glyder.RobotAPIConnector.Config;
using Glyder.RobotAPIConnector.Core.Dtos;
using Glyder.RobotAPIConnector.Core.Helpers;
using Glyder.RobotAPIConnector.Dtos;
using Newtonsoft.Json;
using RestSharp;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;

namespace Glyder.RobotAPIConnector.ApiClasses
{
    public class AITasksApi
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="runtimeConfig"></param>
        public AITasksApi(RuntimeConfig runtimeConfig)
        {
            _runtimeConfig = runtimeConfig;
        }

        /// <summary>
        /// Hello World
        /// </summary>
        /// <returns></returns>
        public RestResponse HelloWorld()
        {
            //http://localhost:8000/

            // Create the request with parameters
            var request = new RestRequest("", Method.Get);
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
        /// Table recognition
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse ProcessPdf(AITaskProcessPdfDto requestData)
        {
            //http://localhost:8000/api/process-pdf
            RestClient client = new RestClient(_runtimeConfig.ApiUrl);

            #region Prepare parameters
            string fileName = !string.IsNullOrEmpty(requestData.fileName) ? requestData.fileName : "somefile.pdf";
            string header = (requestData.header) ? "true" : "false";

            // Determine model
            string model = "";
            if (string.IsNullOrWhiteSpace(requestData.model) || requestData.model.Equals("pps", StringComparison.InvariantCultureIgnoreCase))
            {
                model = "pps";
            }
            else if (requestData.model.Equals("lbl", StringComparison.InvariantCultureIgnoreCase))
            {
                model = "lbl";
            }
            //model = "lbl"; // For testing

            // Determine table_merge
            string table_merge = "";
            if (string.IsNullOrWhiteSpace(requestData.table_merge) || requestData.table_merge.Equals("auto", StringComparison.InvariantCultureIgnoreCase))
            {
                table_merge = "auto";
            }

            // Cleanup selections
            // The frontend sometimes adds [0,[0,0,0,0]] to the selections JSON, but the AI can't handle that
            // The response.Content of api/process-pdf contains an error message instead of the id, and the api/data
            // request therefore also returns an error message. Both return a status 200 (Success) though.
            // Best would be if the AI WebAPI took care of that.
            string selections = requestData.selections.Replace(",[0,[0,0,0,0]]", "");

            // Determine exclusions
            string exclusions = "";
            if (model.Equals("pps", StringComparison.InvariantCultureIgnoreCase))
            {
                exclusions = !string.IsNullOrEmpty(requestData.exclusions) ? requestData.exclusions : "[[0,[0,0,0,0]]]";
                //exclusions = requestData.exclusions;
                //exclusions = "[";
                //for (int i = 0; i < processRequest.Exclusions?.Count; i++)
                //{
                //    //Append , at the end of the entry
                //    if (i >= 1)
                //        exclusions += ",";

                //    exclusions += $"[{processrequest.exclusions[i].pagenumber}," +
                //        $"[{string.join(',', processrequest.exclusions[i].rectangle)}]]";
                //}
                //exclusions += "]";
            }
            else if (model.Equals("lbl", StringComparison.InvariantCultureIgnoreCase))
            {
                //exclusions = JsonConversionHelper.ConvertToLblExclusionJson(requestData.exclusions);
                exclusions = requestData.exclusions;
            }

            
            #endregion Prepare parameters

            // Create the request with parameters

            var request = new RestRequest("/api/process-pdf/", Method.Post);
            request.AlwaysMultipartFormData = true;
            request.AddFile("file", requestData.bytes, fileName, "application/pdf");
            request.AddParameter("header", header);
            request.AddParameter("selections", selections); // For example: "[[0,[9,256,575,87]]]"
            request.AddParameter("exclusions", exclusions);
            request.AddParameter("model", model); // Available values: pps / lbl
            request.AddParameter("table_merge", table_merge); // Available values: auto

            // Execute the request on client
            RestResponse response = client.Execute(request);

            #region van andere method
            //// Create the request with parameters
            //var request = new RestRequest($"api/header-info/", Method.Post);
            //request.AlwaysMultipartFormData = true;
            //request.AddFile("file", bytes, fileName, "application/pdf");

            //// Execute the request on client
            //RestResponse response = client.ExecuteAsync(request).Result; // geen await hier...
            #endregion van andere method

            #region postman
            //var options = new RestClientOptions("")
            //{
            //    MaxTimeout = -1,
            //};
            //var client = new RestClient(options);
            //var request = new RestRequest("http://localhost:8000/api/process-pdf/", Method.Post);
            //request.AlwaysMultipartFormData = true;
            //request.AddFile("file", "/C:/Users/gido.kleijweg/Documents/Pdfs Gerard dd 160523/020623/75068.pdf");
            //request.AddParameter("header", "true");
            //request.AddParameter("selections", "[[0,[9,256,575,87]]]");
            //request.AddParameter("exclusions", "[[0,[0,0,0,0]]]");
            //RestResponse response = await client.ExecuteAsync(request);
            //Console.WriteLine(response.Content);
            #endregion postman

            #region oude code van hier
            // Serialize the updated request data for sending it to the WebAPI
            //var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
//#warning GET for Windows, POST for other OS
//            var request = new RestRequest("/api/process-pdf/", Method.Get);
//            //request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
//            request.AddHeader("Accept", "application/json");
//            request.AddParameter("application/json", json, ParameterType.RequestBody);
//            request.RequestFormat = DataFormat.Json;

//            // Create the client
//            var client = new RestClient(_runtimeConfig.ApiUrl);

//            // Execute the request on client
//            RestResponse response = client.Execute(request);
            #endregion oude code van hier

            // Return the result
            return response;
        }

        /// <summary>
        /// Get status of PDF recognition
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse GetStatus(string key)
        {
            // Create the request with parameters
            var request = new RestRequest($"/api/status/?key={key}", Method.Get);
            //request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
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
        /// Get data of PDF recognition
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public RestResponse GetData(string key)
        {
            // Create the request with parameters
            var request = new RestRequest($"/api/data/?key={key}", Method.Get);
            //request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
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
        /// Creditor regcognition
        /// </summary>
        /// <param name="filepath">Path to the pdf</param>
        /// <returns></returns>
        public RestResponse RecognizeCreditor(string filepath)
        {
            throw new NotImplementedException("Code not converted to .NET 6.0");
            //filepath = @"C:\Temp\210323 Koenraads\Goed\70130 Schroevers.pdf";

            //var client = new HttpClient();
            //var request = new HttpRequestMessage(HttpMethod.Get, "http://localhost:8000/api/creditor");
            //var content = new MultipartFormDataContent();
            ////content.Add(new StreamContent(File.OpenRead(@"C:Temp\210323 Koenraads\Goed\70130 Schroevers.pdf")), "pdf", @"C:\Temp\210323 Koenraads\Goed\70130 Schroevers.pdf");
            //var stream = File.OpenRead(filepath);
            //content.Add(new StreamContent(stream), "pdf", filepath);
            //request.Content = content;
            ////var response = await client.SendAsync(request);
            //var response = client.SendAsync(request).Result;
            //response.EnsureSuccessStatusCode();
            //return null;
            ////Console.WriteLine(await response.Content.ReadAsStringAsync());

            ///*
             
            //// Create the request with parameters
            ////var request = new RestRequest($"/api/creditor/?pdf={filepath}", Method.GET);
            //var request = new RestRequest($"/api/creditor", Method.GET);
            //////request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            ////request.AddHeader("Accept", "application/json");
            ////            request.AddFile(Path.GetFileName(filepath), filepath);
            //request.AddFile("pdf", filepath);
            ////request.RequestFormat = DataFormat.Json;


            ////// nieuw
            //////var fileBytes = File.ReadAllBytes(filepath);
            //////request.AddFile("pdf", fileBytes, Path.GetFileName(filepath), "application/pdf");
            //////var response = await client.ExecuteTaskAsync(request);
            //////nieuw


            //// Create the client
            //var client = new RestClient(_runtimeConfig.ApiUrl);

            //// Execute the request on client
            //IRestResponse response = client.Execute(request);

            //// Return the result
            //return response;

            //*/
        }

        /// <summary>
        /// Creditor regcognition
        /// </summary>
        /// <param name="bytes">Path to the pdf</param>
        /// <returns></returns>
        public RestResponse RecognizeCreditor(byte[] bytes, string fileName = "somefile.pdf")
        {
            //RestClient client = new RestClient("http://localhost:8000/");
            RestClient client = new RestClient(_runtimeConfig.ApiUrl);

            // Create the request with parameters
            var request = new RestRequest($"api/creditor/", Method.Get);
            request.AlwaysMultipartFormData = true;
            request.AddFile("pdf", bytes, fileName, "application/pdf");

            // Execute the request on client
            RestResponse response = client.ExecuteAsync(request).Result; // geen await hier...
            return response;
        }
        // Klopt deze wel? Lijkt niet op opslaan, maar op verwerken van de lijnen
        // Wordt deze wel ergens gebruikt? 
        public RestResponse SaveCreditor(AISaveCreditorDataDto requestData) // Rename
        {
            // http://localhost:8000/api/process-pdf

            // Serialize the updated request data for sending it to the WebAPI
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
            var request = new RestRequest("/api/process-pdf/", Method.Post);
            //request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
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

        public RestResponse SaveNewCreditor(AISaveCreditorDataDto requestData)
        {
            //// Default response object to return from this method if succesful
            //AISaveNewCreditorResponse result = new AISaveNewCreditorResponse();

            // Build the request
            var request = new RestRequest("/api/creditor-save/", Method.Post);
            request.AlwaysMultipartFormData = true;
            request.AddFile("file", requestData.file, requestData.filename, "application/pdf");
            request.AddParameter("company", requestData.company);
            if (!string.IsNullOrEmpty(requestData.selections)) request.AddParameter("selections", requestData.selections);
            if (!string.IsNullOrEmpty(requestData.exclusions)) request.AddParameter("exclusions", requestData.exclusions);

            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            return response;
            //if (!response.IsSuccessStatusCode)
            //{
            //    return BadRequest($"Unable to store the creditor {Environment.NewLine}StatusCode {response.StatusCode}{Environment.NewLine}StatusDescription {response.StatusDescription}");
            //}

            //// Parse data from the response JSON of api/creditor-save
            //dynamic? responseObj = JsonConvert.DeserializeObject<dynamic>(response.Content);
            //if (responseObj != null && Convert.ToInt32(responseObj.response) == 1)
            //{
            //    result.Success = true;
            //}
            //else
            //{
            //    result.Info = $"{response.StatusDescription} ({response.StatusCode})";
            //}
        }

        /// <summary>
        /// Sends a PDF to an header-info endpoint
        /// </summary>
        /// <param name="bytes">A byte array containing the PDF</param>
        /// <param name="fileName">Optional. A filename for the PDF. If not set then "somefile.pdf" is used</param>
        /// <param name="path">Optional. A partial path for the WebAPI call. If not set this will be "api", which results in endpoint path "/api/header-info"</param>
        /// <returns>A JSON containing the result, or an error</returns>
        public RestResponse RecognizeHeaderInfo(byte[] bytes, string fileName = "somefile.pdf", string path = "api")
        {
            // http://localhost:8000/api/header-info/

            RestClient client = new RestClient(_runtimeConfig.ApiUrl);

            // Create the request with parameters
            var request = new RestRequest($"{path}/header-info/", Method.Post);
            request.AlwaysMultipartFormData = true;
            request.AddFile("file", bytes, fileName, "application/pdf");

            // Execute the request on client
            RestResponse response = client.ExecuteAsync(request).Result; // geen await hier...

            return response;
        }

        public RestResponse GetPageInfo(byte[] bytes, string fileName = "somefile.pdf")
        {
            // http://localhost:8000/info/page-info/

            RestClient client = new RestClient(_runtimeConfig.ApiUrl);

            // Create the request with parameters
            var request = new RestRequest($"info/page-info/", Method.Get);
            request.AlwaysMultipartFormData = true;
            request.AddFile("file", bytes, fileName, "application/pdf");

            // Execute the request on client
            RestResponse response = client.ExecuteAsync(request).Result; // geen await hier...

            return response;
        }

        /// <summary>
        /// RestSharp variant van de HttpClient voor WebAPI .NET 6.0 met client certificate / 2 way ssl
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public RestResponse Upload(byte[] bytes, string fileName = "somefile.pdf")
        {
            // Remarks by Gido at May 22th 2023 (conversion of class to .NET 6.0):
            // Cannot add certificate like this in RestSharp 108.0.3
            // There's also an issue with AddFileBytes() - see RecognizeCreditor() for a fix

            throw new NotImplementedException("Code not converted to .NET 6.0");

            //ServicePointManager.Expect100Continue = true;
            //ServicePointManager.DefaultConnectionLimit = 9999;
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;

            //// Create the request with parameters
            //var request = new RestRequest($"/Upload", Method.Post);

            ////request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            //request.RequestFormat = DataFormat.Json;
            //request.AddHeader("Accept", "application/json");
            //request.AddFileBytes("file", bytes, fileName);
            //request.AddParameter("name", fileName);

            //// Create the client
            //var client = new RestClient(_runtimeConfig.ApiUrl);
            //X509Certificate2 certificate = new X509Certificate2(fileName: "test.services.almere.nl.pfx", password: "KC Nederland");
            //client.ClientCertificates = new X509CertificateCollection();
            //client.ClientCertificates.Add(certificate);

            //client.AddDefaultHeader("Content-Type", "multipart/form-data");

            //// Execute the request on client
            //RestResponse response = client.Execute(request);

            //// Return the result
            //return response;
        }

        public RestResponse RegExSearch(AIRegexSearchDto regexSearchDto)
        {
            // http://localhost:8000/api/regex-search/

            RestClient client = new RestClient(_runtimeConfig.ApiUrl);

            // Determine the JSON to send
            string? json = regexSearchDto.RegexString;
            if (string.IsNullOrEmpty(json))
            {
                // Serialize the RegexList for sending it to the WebAPI
                json = JsonConvert.SerializeObject(regexSearchDto.RegexList);
            }

            // Create the request with parameters
            var request = new RestRequest($"api/regex-search/", Method.Get); // Was Post
            request.AlwaysMultipartFormData = true;
            request.AddFile("file", regexSearchDto.Bytes, regexSearchDto.FileName, "application/pdf");
            //request.AddParameter("regex_map", json);
            request.AddParameter("regex_map", json, ParameterType.RequestBody); // ParameterType.RequestBody passes the parameter as form-data.

            request.RequestFormat = DataFormat.Json;

            // Execute the request on client
            RestResponse response = client.ExecuteAsync(request).Result; // geen await hier...

            return response;
        }

        /// <summary>
        /// Sends a PDF to an header-info endpoint
        /// </summary>
        /// <param name="bytes">A byte array containing the PDF</param>
        /// <param name="fileName">Optional. A filename for the PDF. If not set then "somefile.pdf" is used</param>
        /// <param name="path">Optional. A partial path for the WebAPI call. If not set this will be "api", which results in endpoint path "/api/header-info"</param>
        /// <param name="exclusions">Optional. A boolean value</param>
        /// <returns>A JSON containing the result, or an error</returns>
        public RestResponse AutomaticLineRecognition(byte[] bytes, string fileName = "somefile.pdf", string path = "stage", bool exclusions = false)
        {
            // http://localhost:8000/state/pps/
            //string exclusionsJson = $@"""description"": {exclusions}";
            string exclusionsJson = $"{{\"description\": {exclusions.ToString().ToLower()}}}";

            RestClient client = new RestClient(_runtimeConfig.ApiUrl);

            // Create the request with parameters
            var request = new RestRequest($"{path}/pps/", Method.Post);
            request.AlwaysMultipartFormData = true;
            request.AddFile("file", bytes, fileName, "application/pdf");
            request.AddParameter("exclusions", exclusionsJson, ParameterType.RequestBody);
            request.Timeout = TimeSpan.FromMinutes(5); // Set timeout period to 5 minutes

            // Execute the request on client
            RestResponse response = client.ExecuteAsync(request).Result; // geen await hier...

            return response;
        }
    }
}
