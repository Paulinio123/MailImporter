using Glyder.Common.DBConfig.Models;
using Glyder.Common.Extensions;
using Glyder.Common.Names;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Glyder.Common.DBConfig
{
    public class GlyderDBConfig
    {
        // Defaults for Glyder database configuration
        private const string DEFAULT_CONNECTIONSTRING_FORMAT = "Data Source={SQLSERVER};Initial Catalog={DATABASE};User ID={USERID};Password={PASSWORD}";
        private const string DEFAULT_SQLSERVER = @".\SQLEXPRESS"; // Local computer, SQL Server instance SQLEXPRESS
        private const string DEFAULT_DATABASE = "Glyder";
        private const string DEFAULT_USERID = "FS";
        private const string DEFAULT_PASSWORD = "$RRMPJ!";

        // Defaults for ImageCapture database configuration
        private const string DEFAULT_IC_CONNECTIONSTRING_FORMAT = "Data Source={SQLSERVER};Initial Catalog={DATABASE};User ID={USERID};Password={PASSWORD}";
        private const string DEFAULT_IC_INI_FOLDER = @"C:\ProgramData\Scan Sys\ImageCapture";
        private const string DEFAULT_ID_GLOBAL_INI_FILE = "ImageCaptureGlobal.ini";

        public static string? GetGlyderConnectionString(string Database = DEFAULT_DATABASE, int ConnectionTimeOut = 0)
        {
            try
            {
                GlyderDatabaseConfiguration? DBConfig;

                // Read the configuration file and deserialize it
                // Note: Use Robotic Installer plugin CreateDBConfigXML or the empty dbconfig.xml in this project to set Sql Server instance name, user ID and password for Sql Server.
                //       Place the file in folder %PROGRAMDATA%\Glyder\Config\.
                string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + @"\Glyder\Config\dbconfig.xml";

                // Read the xml document into memory. This is necessary for the next step.
                XmlDocument xmlDoc = new();
                string fileContents = File.ReadAllText(path);
                xmlDoc.LoadXml(fileContents.Trim());

                // Determine if it is an old style or new style dbconfig.xml. 
                // Old style dbconfig.xml doesn't support ImageCapture settings, new style dbconfig.xml supports ImageCapture settings
                string glyderNodeXml = "";
                XmlNodeList nodeList = xmlDoc.SelectNodes("/DatabaseConfiguration/Glyder");
                if (nodeList.Count > 0)
                {
                    // New style dbconfig.xml: get the contents of the "/DatabaseConfiguration/Glyder" node and convert it to a usable xml string
                    glyderNodeXml = nodeList[0].OuterXml;
                }
                else
                {
                    // Old style dbconfig.xml: get the full document contents
                    glyderNodeXml = $"<Glyder>{xmlDoc.DocumentElement.InnerXml}</Glyder>";
                }
                
                // Get the GlyderDatabaseConfiguration object containing the Glyder database settings
                using (StringReader reader = new(glyderNodeXml))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(GlyderDatabaseConfiguration));
                    DBConfig = (GlyderDatabaseConfiguration)serializer.Deserialize(reader);
                    reader.Close();
                }

                // Set variables to the value set in dbconfig.xml or use the default value
                string connectionStringFormat = (DBConfig != null) ? DBConfig.ConnectionStringFormat : "";
                string sqlServer = (DBConfig != null) ? DBConfig.SqlServer : "";
                string userID = (DBConfig != null) ? DBConfig.UserID : "";
                string password = (DBConfig != null) ? DBConfig.Password : "";

                if (string.IsNullOrWhiteSpace(connectionStringFormat))
                {
                    connectionStringFormat = DEFAULT_CONNECTIONSTRING_FORMAT;
                }

                if (string.IsNullOrWhiteSpace(sqlServer))
                {
                    sqlServer = DEFAULT_SQLSERVER;
                }

                if (string.IsNullOrWhiteSpace(userID))
                {
                    userID = DEFAULT_USERID;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    password = DEFAULT_PASSWORD;
                }

                // Compose the connectionstring using above variables
                string connectionString = connectionStringFormat
                    .ReplaceString("{SQLSERVER}", sqlServer, StringComparison.InvariantCultureIgnoreCase)
                    .ReplaceString("{DATABASE}", Database, StringComparison.InvariantCultureIgnoreCase)
                    .ReplaceString("{USERID}", userID, StringComparison.InvariantCultureIgnoreCase)
                    .ReplaceString("{PASSWORD}", password, StringComparison.InvariantCultureIgnoreCase);
                if (ConnectionTimeOut > 0)
                {
                    connectionString += $"; Connect TimeOut={ConnectionTimeOut}";
                }
                return connectionString;
            }
            catch (Exception ex) // Could not find the dbconfig.xml file or logging to GlyderLogging failed
            {
                try
                {
                    using (System.Diagnostics.EventLog eventLog = new System.Diagnostics.EventLog("Application"))
                    {
                        eventLog.Source = EventLogNames.Glyder_DBConfig;
                        eventLog.WriteEntry(ex.ToString(), System.Diagnostics.EventLogEntryType.Error);
                    }
                }
                catch
                {
                    // Failed: no access to the EventLog
                }

                if (ex.Message.StartsWith("Could not find a part of the path", StringComparison.Ordinal))
                {
                    return null;
                }

                string connectionString = $"Data Source={DEFAULT_SQLSERVER};Initial Catalog={DEFAULT_DATABASE};User Id={DEFAULT_USERID};Password={DEFAULT_PASSWORD};";
                SqlConnectionStringBuilder builder = new(connectionString);
                return builder.ConnectionString;
            }
        }

        public static string GetImageCaptureConnectionString(int ConnectionTimeOut = 0)
        {
            ImageCaptureDatabaseConfiguration? ICConfig;
            string[] allLines;

            //////////////
            // Read the configuration file and deserialize it
            // Note: Use Robotic Installer plugin CreateDBConfigXML or the empty dbconfig.xml in this project to set Sql Server instance name, user ID and password for Sql Server.
            //       Place the file in folder %PROGRAMDATA%\Glyder\Config\.
            string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + @"\Glyder\Config\dbconfig.xml";

            // Read the xml document into memory. This is necessary for the next step.
            XmlDocument xmlDoc = new();
            xmlDoc.Load(path);

            // Determine if it is an old style or new style dbconfig.xml. 
            // Old style dbconfig.xml doesn't support ImageCapture settings, new style dbconfig.xml supports ImageCapture settings
            XmlNodeList nodeList = xmlDoc.SelectNodes("/DatabaseConfiguration/ImageCapture");
            if (nodeList.Count == 0)
            {
                // Old style dbconfig.xml: there is no ImageCapture node
                throw new NotSupportedException("No ImageCapture node found at expected place in dbconfig.xml");
            }

            // Get the ImageCaptureDatabaseConfiguration object containing the Glyder database settings
            using (StringReader reader = new(xmlDoc.DocumentElement.OuterXml))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(DatabaseConfiguration));
                DatabaseConfiguration databaseConfiguration = (DatabaseConfiguration)serializer.Deserialize(reader);
                ICConfig = databaseConfiguration.ImageCapture;
                reader.Close();
            }

            // Set variables to the value set in dbconfig.xml or use the default value
            string connectionStringFormat = (ICConfig != null) ? ICConfig.ConnectionStringFormat : "";
            string imageCaptureIniFolder = (ICConfig != null) ? ICConfig.IniFolder : "";
            string imageCaptureGlobalIniFile = (ICConfig != null) ? ICConfig.GlobalIniFile : "";
            if (string.IsNullOrWhiteSpace(connectionStringFormat))
            {
                connectionStringFormat = DEFAULT_IC_CONNECTIONSTRING_FORMAT;
            }
            if (string.IsNullOrWhiteSpace(imageCaptureIniFolder))
            {
                imageCaptureIniFolder = DEFAULT_IC_INI_FOLDER;
            }
            if (string.IsNullOrWhiteSpace(imageCaptureGlobalIniFile))
            {
                imageCaptureGlobalIniFile = DEFAULT_ID_GLOBAL_INI_FILE;
            }

            // Check if the ImageCapture file exists
            string imageCaptureIniPath = Path.Combine(imageCaptureIniFolder, imageCaptureGlobalIniFile);
            if (!File.Exists(imageCaptureIniPath)) throw new FileNotFoundException($"File not found: {imageCaptureIniPath}");

            // Read all lines of the Image Capture global ini file
            allLines = File.ReadAllLines(imageCaptureIniPath);

            // Get all [Database_x.y] and [SqlServer_x.y] entries from the image capture global ini file
            List<string> databaseSections = new();
            List<string> sqlServerSections = new();
            foreach (string line in allLines)
            {
                if (line.StartsWith("[Database_", StringComparison.Ordinal) && line.EndsWith(']'))
                {
                    databaseSections.Add(line);
                }
                if (line.StartsWith("[SqlServer_", StringComparison.Ordinal) && line.EndsWith(']'))
                {
                    sqlServerSections.Add(line);
                }
            }

            // Sort the lists
            databaseSections.Sort();
            sqlServerSections.Sort();

            // Get the latest sections
            string latestDatabaseSection = databaseSections.LastOrDefault();
            string latestSqlServerSection = sqlServerSections.LastOrDefault();

            // Error handling
            if (latestDatabaseSection == null) throw new Exception("Database section not defined.");
            if (latestSqlServerSection == null) throw new Exception("SqlServer section not defined.");

            // Get the section contents
            Dictionary<string, string> sqlServerSection = GetIniSection(allLines, latestSqlServerSection);
            Dictionary<string, string> databaseSection = GetIniSection(allLines, latestDatabaseSection);

            string instance = sqlServerSection["Instance"];
            string databasename = databaseSection["Name"];
            string username = databaseSection["UserName"];
            string password = databaseSection["Password"];

            string connectionString = connectionStringFormat
                .ReplaceString("{SQLSERVER}", instance, StringComparison.InvariantCultureIgnoreCase)
                .ReplaceString("{DATABASE}", databasename, StringComparison.InvariantCultureIgnoreCase)
                .ReplaceString("{USERID}", username, StringComparison.InvariantCultureIgnoreCase)
                .ReplaceString("{PASSWORD}", password, StringComparison.InvariantCultureIgnoreCase);
            if (ConnectionTimeOut > 0)
            {
                connectionString += $"; Connect TimeOut={ConnectionTimeOut}";
            }
            return connectionString;
        }

        private static Dictionary<string, string> GetIniSection(string[] AllLines, string SectionName)
        {
            Dictionary<string, string> result = new();

            bool addLine = false;

            foreach (string line in AllLines)
            {
                if (addLine && line.StartsWith('[') && line.EndsWith(']')) addLine = false; // Turns of addLine for next sections
                if (addLine && !line.StartsWith('[') && !line.EndsWith(']'))
                {
                    if (line.Contains('='))
                    {
                        string key = line.Split('=')[0];
                        string value = line[(key.Length + 1)..];
                        result.Add(key, value);
                    }
                    else
                    {
                        result.Add(line.Split('=')[0], "");
                    }
                }
                if (line == SectionName) addLine = true; // Turns on addLine for this section
            }

            return result;
        }

        public static string GetSqlServer(int ConnectionTimeOut = 0)
        {
            try
            {
                GlyderDatabaseConfiguration DBConfig;

                // Read the configuration file and deserialize it
                // Note: Use Robotic Installer plugin CreateDBConfigXML or the empty dbconfig.xml in this project to set Sql Server instance name, user ID and password for Sql Server.
                //       Place the file in folder %PROGRAMDATA%\Glyder\Config\.
                string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + @"\Glyder\Config\dbconfig.xml";

                // Read the xml document into memory. This is necessary for the next step.
                XmlDocument xmlDoc = new();
                string fileContents = File.ReadAllText(path);
                xmlDoc.LoadXml(fileContents.Trim());

                // Determine if it is an old style or new style dbconfig.xml. 
                // Old style dbconfig.xml doesn't support ImageCapture settings, new style dbconfig.xml supports ImageCapture settings
                string glyderNodeXml = "";
                XmlNodeList nodeList = xmlDoc.SelectNodes("/DatabaseConfiguration/Glyder");
                if (nodeList.Count > 0)
                {
                    // New style dbconfig.xml: get the contents of the "/DatabaseConfiguration/Glyder" node and convert it to a usable xml string
                    glyderNodeXml = nodeList[0].OuterXml;
                }
                else
                {
                    // Old style dbconfig.xml: get the full document contents
                    glyderNodeXml = $"<Glyder>{xmlDoc.DocumentElement.InnerXml}</Glyder>";
                }

                // Get the GlyderDatabaseConfiguration object containing the Glyder database settings
                using (StringReader reader = new(glyderNodeXml))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(GlyderDatabaseConfiguration));
                    DBConfig = (GlyderDatabaseConfiguration)serializer.Deserialize(reader);
                    reader.Close();
                }

                // Determine the value of sqlServer. This is either the value in dbconfig.xml node SqlServer or the default value if not present.
                string sqlServer = (DBConfig != null) ? DBConfig.SqlServer : "";
                if (string.IsNullOrWhiteSpace(sqlServer))
                {
                    sqlServer = DEFAULT_SQLSERVER;
                }

                return sqlServer;
            }
            catch (Exception ex) // Could not find the dbconfig.xml file or logging to GlyderLogging failed
            {
                if (ex.Message.StartsWith("Could not find a part of the path", StringComparison.Ordinal))
                {
                    return null;
                }

                return DEFAULT_SQLSERVER;
            }
        }
    }
}