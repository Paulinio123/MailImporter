using GIP.WebApi.GlyderCommonClasses;
using Glyder.RobotAPIConnector.Dtos;
using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace GIP.WebApi.Helpers
{
    public class ConfigHelper
    {
        public static ApiConnectionConfig GetApiConnectionConfig()
        {
            ApiConnectionConfig result = null;

            try
            {
                CommonConfiguration glyderConfig = new CommonConfiguration(AppSettings.GetApplicationSettings());
                XmlDocument xmlDoc = glyderConfig.LoadConfiguration(Guid.Empty);

                // Deserialize the xml
                XmlSerializer serializer = new XmlSerializer(typeof(ApiConnectionConfig));
                using (TextReader txtReader = new StringReader(xmlDoc.OuterXml))
                {
                    result = (ApiConnectionConfig)serializer.Deserialize(txtReader);
                }
            }
            catch (Exception ex)
            {
                LogHelper logHelper = new LogHelper(Guid.Empty);
                logHelper.WriteErrorToLog(ex);
            }

            return result;
        }
    }
}
