using Glyder.RobotAPIConnector.Config;
using Glyder.RobotAPIConnector.Dtos;
using Newtonsoft.Json;
using RestSharp;
using System;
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

            // Serialize the updated request data for sending it to the WebAPI
            var json = JsonConvert.SerializeObject(requestData);

            // Create the request with parameters
#warning GET for Windows, POST for other OS
            var request = new RestRequest("/api/process-pdf/", Method.Get);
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
            filepath = @"C:\Temp\210323 Koenraads\Goed\70130 Schroevers.pdf";

            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, "http://localhost:8000/api/creditor");
            var content = new MultipartFormDataContent();
            //content.Add(new StreamContent(File.OpenRead(@"C:Temp\210323 Koenraads\Goed\70130 Schroevers.pdf")), "pdf", @"C:\Temp\210323 Koenraads\Goed\70130 Schroevers.pdf");
            var stream = File.OpenRead(filepath);
            content.Add(new StreamContent(stream), "pdf", filepath);
            request.Content = content;
            //var response = await client.SendAsync(request);
            var response = client.SendAsync(request).Result;
            response.EnsureSuccessStatusCode();
            return null;
            //Console.WriteLine(await response.Content.ReadAsStringAsync());

            /*
             
            // Create the request with parameters
            //var request = new RestRequest($"/api/creditor/?pdf={filepath}", Method.Get);
            var request = new RestRequest($"/api/creditor", Method.Get);
            ////request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            //request.AddHeader("Accept", "application/json");
            //            request.AddFile(Path.GetFileName(filepath), filepath);
            request.AddFile("pdf", filepath);
            //request.RequestFormat = DataFormat.Json;


            //// nieuw
            ////var fileBytes = File.ReadAllBytes(filepath);
            ////request.AddFile("pdf", fileBytes, Path.GetFileName(filepath), "application/pdf");
            ////var response = await client.ExecuteTaskAsync(request);
            ////nieuw


            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;

            */
        }

        /// <summary>
        /// Creditor regcognition
        /// </summary>
        /// <param name="bytes">Path to the pdf</param>
        /// <returns></returns>
        public RestResponse RecognizeCreditor(byte[] bytes, string fileName = "somefile.pdf")
        {
            throw new NotImplementedException();

            // See Glyder.RobotAPIConnector.Core project as this does not work in .NET Framework (but it is working in .NET 6.0)

            //#region test 17 mei 2023
            ////filepath = @"C:\Temp\210323 Koenraads\Goed\70130 Schroevers.pdf";

            //var client = new HttpClient();
            //var request = new HttpRequestMessage(HttpMethod.Get, "http://localhost:8000/api/creditor");
            //var content = new MultipartFormDataContent();
            ////content.Add(new StreamContent(File.OpenRead(@"C:Temp\210323 Koenraads\Goed\70130 Schroevers.pdf")), "pdf", @"C:\Temp\210323 Koenraads\Goed\70130 Schroevers.pdf");
            ////////////var stream = File.OpenRead(filepath);
            //MemoryStream stream = new MemoryStream();
            //BinaryWriter binaryWriter = new BinaryWriter(stream);
            //binaryWriter.Write(bytes);
            ////////////content.Add(new StreamContent(stream), "pdf", filepath);
            //content.Add(new StreamContent(stream), "pdf", fileName);
            //request.Content = content;
            ////var response = await client.SendAsync(request);
            //var response = client.SendAsync(request).Result;
            //response.EnsureSuccessStatusCode();
            //return null;
            //#endregion test 17 mei 2023




            //// Zoals in Portal App
            //RestClient client = new RestClient("http://127.0.0.1:8000/api/");
            //RestRequest request = new RestRequest("creditor/", Method.Get);
            //request.AddFileBytes("pdf", bytes, fileName, "application/pdf");
            ////request.AddHeader("Content-Type", "multipart/form-data;");
            //request.AddHeader("Accept", "*/*");
            //request.AddHeader("Accept-Encoding", "gzip, deflate, br");
            ////request.AddHeader("Connection", "keep-alive");
            //request.AlwaysMultipartFormData = true;
            //request.RequestFormat = DataFormat.Json;

            //RestResponse response = client.Execute(request);
            //return response;


            //// Via Postman
            //var options = new RestClientOptions("")
            //{
            //    MaxTimeout = -1,
            //};
            //var client = new RestClient(options);
            ////var client = new RestClient(@"http://localhost:8000");
            //var request = new RestRequest("/api/creditor", Method.Get);
            //request.AlwaysMultipartFormData = true;
            //request.AddFile("pdf", @"C:\Temp\210323 Koenraads\Goed\70130 Schroevers.pdf");
            //RestResponse response = client.Execute(request);
            //return response;


            /*
             * 
            // Create the request with parameters
            //var request = new RestRequest($"/api/creditor/?pdf={filepath}", Method.Get);
            var request = new RestRequest($"/api/creditor", Method.Get);
            ////request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            //request.AddHeader("Accept", "application/json");
            //            request.AddFile(Path.GetFileName(filepath), filepath);
                        request.AddFileBytes("pdf", bytes, fileName, "application/pdf");
            //request.AddFile("pdf", bytes);
            //request.RequestFormat = DataFormat.Json;


            // nieuw
            //var fileBytes = File.ReadAllBytes(filepath);
            //request.AddFile("pdf", bytes, fileName, "application/pdf");
            //var response = await client.ExecuteTaskAsync(request);
            //nieuw


            // Create the client
            var client = new RestClient(_runtimeConfig.ApiUrl);

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;

            */
        }

        public RestResponse SaveCreditor(AISaveCreditorDataDto requestData)
        {
            //http://localhost:8000/api/process-pdf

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

        /// <summary>
        /// RestSharp variant van de HttpClient voor WebAPI .NET 6.0 met client certificate / 2 way ssl
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public RestResponse Upload(byte[] bytes, string fileName = "somefile.pdf")
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.DefaultConnectionLimit = 9999;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;

            // Create the request with parameters
            var request = new RestRequest($"/Upload", Method.Post);

            //request.AddParameter("Authorization", string.Format("Bearer " + _runtimeConfig.AuthToken), ParameterType.HttpHeader);
            request.RequestFormat = DataFormat.Json;
            request.AddHeader("Accept", "application/json");
            request.AddFile("file", bytes, fileName);
            request.AddParameter("name", fileName);

            // Create the client with certificate
            X509Certificate2 certificate = new X509Certificate2(fileName: "test.services.almere.nl.pfx", password: "KC Nederland");
            var options = new RestClientOptions(_runtimeConfig.ApiUrl)
            {
                ClientCertificates = new System.Security.Cryptography.X509Certificates.X509CertificateCollection { certificate }
            };
            var client = new RestClient(options);

            client.AddDefaultHeader("Content-Type", "multipart/form-data");

            // Execute the request on client
            RestResponse response = client.Execute(request);

            // Return the result
            return response;
        }
    }
}
