using GIP.Core.ViewModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace GIP.WebApi.Client
{
    public class GipClient
    {
        private const string Url = "https://gip-api.demo-server.ml/";

        private readonly HttpClient client;

        public GipClient()
        {
            client = new HttpClient();
        }
    }
}
