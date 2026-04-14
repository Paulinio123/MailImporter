using System.Xml.Serialization;

namespace GIP.Core.Services.DBConfig.Models
{
    /// <summary>
    /// Class containing properties to compose a connectionstring for any Glyder database.
    /// This class is also used for the 'classic' style dbconfig.xml.
    /// </summary>
    [XmlRoot(ElementName = "Glyder")]
    public class GlyderDatabaseConfiguration
    {
        /// <summary>
        /// Property to set the format of the connectionstring. 
        /// Use {SqlServer}, {UserID}, {Password}
        /// </summary>
        public string ConnectionStringFormat { get; set; }
        public string SqlServer { get; set; }
        public string UserID { get; set; }
        public string Password { get; set; }
    }

    /// <summary>
    /// Class containing properties to compose a connectionstring for ImageCapture database
    /// </summary>
    public class ImageCaptureDatabaseConfiguration
    {
        public string ConnectionStringFormat { get; set; }
        public string IniFolder { get; set; }
        public string GlobalIniFile { get; set; }
    }

    /// <summary>
    /// Class for the entire dbconfig.xml
    /// </summary>
    public class DatabaseConfiguration
    {
        public GlyderDatabaseConfiguration Glyder { get; set; }
        public ImageCaptureDatabaseConfiguration ImageCapture { get; set; }
    }
}
