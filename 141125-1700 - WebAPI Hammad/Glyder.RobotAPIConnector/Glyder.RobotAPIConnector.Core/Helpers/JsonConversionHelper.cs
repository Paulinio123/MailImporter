using Newtonsoft.Json.Linq;

namespace Glyder.RobotAPIConnector.Core.Helpers
{
    internal static class JsonConversionHelper
    {
        public static string ConvertToLblExclusionJson(string inputJson)
        {
            JArray jsonArray = JArray.Parse(inputJson);

            List<JObject> resultObjects = new List<JObject>();

            //JObject descriptionObject = new JObject();
            //descriptionObject.Add("type", "description");
            //descriptionObject.Add("description", "$n");
            //resultObjects.Add(descriptionObject);

            foreach (JArray item in jsonArray)
            {
                JObject locationObject = new JObject();
                locationObject.Add("type", "location");
                locationObject.Add("location", item);
                resultObjects.Add(locationObject);
            }

            JArray resultArray = new JArray(resultObjects);
            return resultArray.ToString();
        }
    }
}
