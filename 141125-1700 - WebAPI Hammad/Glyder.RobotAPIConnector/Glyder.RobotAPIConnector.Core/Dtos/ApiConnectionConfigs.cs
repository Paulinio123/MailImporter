using System.Collections.Generic;
using System.Xml.Serialization;

namespace Glyder.RobotAPIConnector.Dtos
{
    [XmlRoot(ElementName = "ApiConnectionConfigs")]
    public class ApiConnectionConfigs
    {
        [XmlArray("List")]
        [XmlArrayItem(ElementName = "ApiConnectionConfig")]
        public List<ApiConnectionConfig> List { get; set; }
    }
}
