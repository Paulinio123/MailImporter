using Glyder.Common.Configuration.Models;
using System;

namespace GIP.WebApi
{
    public static class AppSettings
    {
        public static Guid ApplicationGuid = Guid.Parse("1277fd4f-9100-40e8-a352-71e2c1f0b115");
        public static string ApplicationName = "Glyder.RobotTemplateLibrary";
        public static string ApplicationDescription = "Glyder Robot Template Library";
        public static string EventLogSource = "Glyder.RobotTemplateLibrary";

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
