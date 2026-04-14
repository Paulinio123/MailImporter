using Glyder.Common.Configuration.Models;
using Glyder.Common.Names;
using System;
namespace Glyder.RobotAPIConnector
{
    public static class AppSettings
    {
        public static Guid ApplicationGuid = Guid.Parse("35ad4cfd-7dfd-4261-a5d5-60564f455648");
        public static string ApplicationName = "Glyder Robot API Connector";
        public static string ApplicationDescription = "Handles communication with Glyder Invoice Processor API.";
        public static string EventLogSource = "Glyder Robot API Connector"; // Add to Glyder.Common.Names?

        public static ApplicationSettings GetApplicationSettings()
        {
            return new ApplicationSettings
            {
                ApplicationGuid = ApplicationGuid,
                ApplicationName = ApplicationName,
                ApplicationDescription = ApplicationDescription,
                EventLogSource = EventLogSource
            };
        }
    }
}
