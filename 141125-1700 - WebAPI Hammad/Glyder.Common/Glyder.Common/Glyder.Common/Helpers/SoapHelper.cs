using System;
using System.Net;

namespace Glyder.Common.Helpers
{
    public static class SoapHelper
    {
        [Obsolete("Not in use now")]
        public static HttpWebRequest CreateUTF8WebRequest(string url, string action)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.Headers.Add("SOAPAction", action);
            webRequest.ContentType = "text/xml;charset=\"utf-8\"";
            webRequest.Accept = "text/xml";
            webRequest.Method = "POST";
            return webRequest;
        }
    }
}
