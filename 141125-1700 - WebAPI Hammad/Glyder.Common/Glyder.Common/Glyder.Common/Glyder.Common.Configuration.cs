using Glyder.Common.Names;
using Glyder.Common.Configuration.Models;
using Glyder.Common.Configuration.Names;
using Glyder.Common.DBConfig;
using Glyder.Common.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace Glyder.Common.Configuration
{
    public class GlyderConfiguration
    {
        public ApplicationSettings? ApplicationSettings { get; private set; }
        public Exception? Exception { get; private set; }

        // Members for logging
        public string EventLogSource { get; private set; } = EventLogNames.Glyder_Configuration;
        public Guid ApplicationGuid { get; private set; }
        public Guid CustomerGuid { get; set; }

        // Private fields
        private readonly string _masterConnectionString;
        private readonly string _glyderConnectionString;
        private readonly string _glyderConfigurationConnectionString;
        private bool _instantiatedSuccessfully = false;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="appSettings"></param>
        public GlyderConfiguration(ApplicationSettings appSettings)
        {
            Exception = null;

            try
            {
                var validationErrors = appSettings.GetValidationErrors();
                if (validationErrors.Any())
                {
                    throw new Exception($"Could not initialize GlyderConfiguration: {Environment.NewLine}{string.Join(Environment.NewLine, validationErrors)}");
                }

                ApplicationSettings = appSettings;

                // Get connectionstrings
                _masterConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.Master);
                _glyderConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.Glyder);
                _glyderConfigurationConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.GlyderConfiguration);

                // Create the database and tables if necessary
                CreateDBAndTablesIfNotExists();

                // Register the application
                RegisterApplication();

                _instantiatedSuccessfully = true;
            }
            catch (Exception ex)
            {
                Exception = ex;
                _instantiatedSuccessfully = false;
            }

        }

        /// <summary>
        /// Constructor. 
        /// Note: CustomerGuid can be updated using the property.
        /// </summary>
        /// <param name="ApplicationGuid"></param>
        /// <param name="CustomerGuid"></param>
        /// <param name="EventLogSource"></param>
        public GlyderConfiguration(Guid ApplicationGuid, Guid CustomerGuid, string EventLogSource)
        {
            // Set properties
            this.ApplicationGuid = ApplicationGuid;
            this.CustomerGuid = CustomerGuid;
            if (!string.IsNullOrWhiteSpace(EventLogSource)) this.EventLogSource = EventLogSource;

            // Get connectionstrings
            _glyderConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.Glyder);
            _glyderConfigurationConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.GlyderConfiguration);

            // Create the database and tables if necessary
            CreateDBAndTablesIfNotExists();
        }

        /// <summary>
        /// Creates the database and tables for configuration if they do not exist yet.
        /// </summary>
        /// <returns></returns>
        public bool CreateDBAndTablesIfNotExists()
        {
            try
            {
                string createDBQuery = $@"USE [{DatabaseNames.Master}]
SET NOEXEC OFF
If(db_id(N'{DatabaseNames.GlyderConfiguration}') IS NULL)
BEGIN
  PRINT('Creating [{DatabaseNames.GlyderConfiguration}] database')
  CREATE Database[{DatabaseNames.GlyderConfiguration}]
END

if exists (select 1 from sys.databases where name = '{DatabaseNames.GlyderConfiguration}' and recovery_model_desc != 'SIMPLE')
begin
  ALTER DATABASE [{DatabaseNames.GlyderConfiguration}] SET RECOVERY SIMPLE;
end

if exists (select 1 from sys.databases where name = '{DatabaseNames.GlyderConfiguration}' and is_auto_close_on = 1)
begin
  ALTER DATABASE [{DatabaseNames.GlyderConfiguration}] SET AUTO_CLOSE OFF WITH NO_WAIT;
end";

                string createTablesQuery = $@"USE [{DatabaseNames.GlyderConfiguration}]

                SET ANSI_NULLS ON
                SET QUOTED_IDENTIFIER ON
                SET ANSI_PADDING ON

                if OBJECT_ID('{TableNames.Configurations}', 'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[{TableNames.Configurations}](
	                [ID] [int] IDENTITY(1,1) NOT NULL,
	                [ApplicationGuid] [uniqueidentifier] NULL,
	                [Version] [int] NULL,
	                [Configuration] [xml] NULL,
	                [CustomerGuid] [uniqueidentifier] NULL,
                     CONSTRAINT [PK_{TableNames.Configurations}] PRIMARY KEY CLUSTERED 
                    (
	                    [ID] ASC
                    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                END
                ELSE
                BEGIN
                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'ApplicationGuid' AND Object_ID = Object_ID(N'dbo.[{TableNames.Configurations}]'))
                    BEGIN
                      ALTER TABLE {TableNames.Configurations}
                      ADD ApplicationGuid uniqueidentifier null
                    END
                END

                if OBJECT_ID('{TableNames.Applications}', 'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[{TableNames.Applications}](
	                    [ID] [int] NULL,
	                    [Guid] [uniqueidentifier],
	                    [Name] [varchar](255) NULL,
	                    [Description] nvarchar(max) null,
	                    [Active] [bit] NULL,
	                    [ConfigurationTemplate] [xml] NULL
                    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                END
                ELSE
                BEGIN
                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'Description' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                      ALTER TABLE {TableNames.Applications}
                      ADD Description nvarchar(max) null
                    END
                END
";

                using (SqlConnection connection = new(_masterConnectionString))
                {
                    using (SqlCommand command = new(createDBQuery, connection))
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        command.CommandText = createTablesQuery;
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Exception = new Exception($"Error creating/updating database structure for database {DatabaseNames.GlyderConfiguration}.", ex);
                return false;
            }
        }

        /// <summary>
        /// Retrieves customer-specific configuration xml for an application.
        /// </summary>
        /// <param name="CustomerGuid">A Guid for identifying the customer</param>
        /// <param name="Version">The version of the configuration xml structure. Use null for the latest version.</param>
        /// <returns>An XmlDocument containing the retrieved configuration xml, or an empty XmlDocument if anything went wrong.</returns>
        public XmlDocument LoadConfiguration(Guid CustomerGuid, string? Version = null)
        {
            // If there was an exception at instantiation time, leave the exception as is and just return an empty XmlDocument.
            if (!_instantiatedSuccessfully)
            {
                return new();
            }

            // Try loading the configuration xml
            XmlDocument xmlDocument = new();
            Exception = null;
            try
            {
                string query = "";

                if (string.IsNullOrEmpty(Version))
                {
                    query = $@"SELECT TOP 1 Configuration 
                           FROM [{TableNames.Configurations}] 
                           WHERE ApplicationGuid = @ApplicationGuid 
                             AND isnull(CustomerGuid, '00000000-0000-0000-0000-000000000000') = @CustomerGuid
                           ORDER BY ID DESC";
                }
                else
                {
                    query = $@"SELECT TOP 1 Configuration 
                           FROM [{TableNames.Configurations}] 
                           WHERE ApplicationGuid = @ApplicationGuid 
                             AND isnull(CustomerGuid, '00000000-0000-0000-0000-000000000000') = @CustomerGuid
                             AND Version = @Version
                           ORDER BY ID DESC; ";
                }

                using (SqlConnection connection = new(_glyderConfigurationConnectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new(query, connection))
                    {
                        command.Parameters.AddWithValue("ApplicationGuid", new SqlGuid(ApplicationSettings.ApplicationGuid));
                        if (!string.IsNullOrEmpty(Version))
                        {
                            command.Parameters.AddWithValue("Version", new SqlString(Version));
                        }
                        command.Parameters.AddWithValue("CustomerGuid", new SqlGuid(CustomerGuid));

                        XmlReader reader = command.ExecuteXmlReader();

                        if (reader.Read()) xmlDocument.Load(reader);

                        // Check if there is a result
                        if (String.IsNullOrEmpty(xmlDocument.OuterXml))
                        {
                            Exception = new Exception("Configuration not present in database", new Exception($"ApplicationGuid = {ApplicationSettings.ApplicationGuid}, CustomerGuid = {CustomerGuid}"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Exception = ex;
            }

            return xmlDocument;
        }

        /// <summary>
        /// Stores customer-specific configuration xml for an application.
        /// </summary>
        /// <param name="CustomerGuid">A Guid for identifying the customer</param>
        /// <param name="Version">The version of the configuration xml structure</param>
        /// <param name="Configuration">The configuration xml</param>
        public void SaveConfiguration(Guid CustomerGuid, string Version, XmlDocument Configuration)
        {
            // If there was an exception at instantiation time, leave the exception as is and just return.
            if (!_instantiatedSuccessfully)
            {
                return;
            }

            // Try saving the configuration xml
            Exception = null;

            string query = $@"IF NOT EXISTS(SELECT 1 FROM [{TableNames.Configurations}] WHERE [ApplicationGuid] = @ApplicationGuid AND [CustomerGuid] = @CustomerGuid AND [Version] = @Version)
                              BEGIN
                                INSERT INTO [{TableNames.Configurations}] 
                                  (ApplicationGuid, Version, Configuration, CustomerGuid) 
                                VALUES 
                                  (@ApplicationGuid, @Version, @Configuration, @CustomerGuid);
                              END
                              ELSE
                              BEGIN
                                UPDATE [{TableNames.Configurations}] 
                                SET Configuration = @Configuration
                                WHERE [ApplicationGuid] = @ApplicationGuid AND [CustomerGuid] = @CustomerGuid AND [Version] = @Version
                              END";

            using (SqlConnection connection = new(_glyderConfigurationConnectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    // Remember to specify the SqlTransaction *name* (transaction)
                    SqlCommand command = new(query, connection, transaction);
                    command.Parameters.AddWithValue("ApplicationGuid", new SqlGuid(ApplicationSettings.ApplicationGuid));
                    command.Parameters.AddWithValue("Version", new SqlString(Version));
                    command.Parameters.AddWithValue("Configuration", new SqlXml(new XmlNodeReader(Configuration)));
                    command.Parameters.AddWithValue("CustomerGuid", new SqlGuid(CustomerGuid));
                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch (SqlException ex)
                {
                    //2627 = inserting duplicate key fail. Lets the procedure continue although an identity insert fail occurs
                    if (ex.Number == 2627)
                    {
                        transaction.Rollback();
                    }
                    else
                    {
                        Exception = ex; // Another Sql error, pass it to the Exception property
                    }
                }
                catch (Exception ex)
                {
                    Exception = ex; // A non-Sql error, pass it to the Exception property
                }
            }
        }

        /// <summary>
        /// Checks if application is registered. If not, register the application
        /// </summary>
        /// <returns></returns>
        private bool RegisterApplication()
        {
            try
            {
                string query = $@"IF NOT EXISTS(SELECT 1 FROM [{TableNames.Applications}] WHERE [Guid] = @ApplicationGuid)
                              BEGIN
                                INSERT INTO [{TableNames.Applications}] 
                                    (Guid, Name, Active, ConfigurationTemplate, Description) 
                                    VALUES 
                                    (@ApplicationGuid, @ApplicationName, 1, NULL, @ApplicationDescription);
                              END";

                using (SqlConnection connection = new(_glyderConfigurationConnectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new(query, connection))
                    {
                        command.Parameters.AddWithValue("ApplicationGuid", new SqlGuid(ApplicationSettings.ApplicationGuid));
                        command.Parameters.AddWithValue("ApplicationName", new SqlString(ApplicationSettings.ApplicationName));
                        command.Parameters.AddWithValue("ApplicationDescription", new SqlString(ApplicationSettings.ApplicationDescription));
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Exception = ex;
            }

            return true;
        }

        public GlyderGlobalConfiguration GetGlobalConfig()
        {
            GlyderGlobalConfiguration result;

            // Load the global configuration from GlyderConfiguration
            XmlDocument xmlDoc = LoadGlobalConfiguration();

            // Deserialize the xml
            XmlSerializer serializer = new(typeof(GlyderGlobalConfiguration));
            using (StringReader txtReader = new(xmlDoc.OuterXml))
            {
                result = (GlyderGlobalConfiguration)serializer.Deserialize(txtReader);
            }

            return result;

        }
        /// <summary>
        /// Retrieves configuration xml shared by multiple applications (Workspace, StateService, ...).
        /// The record in GlyderConfiguration always uses ApplicationGuid 635cfe76-ba3f-4fda-a136-fb4e0a2a68f5 
        /// and CustomerGuid 00000000-0000-0000-0000-000000000000.
        /// </summary>
        /// <param name="Version">For future use</param>
        /// <returns></returns>
        private XmlDocument LoadGlobalConfiguration(string? Version = null)
        {
            Guid ggcApplicationGuid = Guid.Parse("635cfe76-ba3f-4fda-a136-fb4e0a2a68f5");
            Guid ggcCustomerGuid = Guid.Empty;

            // If there was an exception at instantiation time, leave the exception as is and just return an empty XmlDocument.
            if (!_instantiatedSuccessfully)
            {
                return new();
            }

            // Try loading the configuration xml
            XmlDocument xmlDocument = new();
            Exception = null;
            try
            {
                string query = "";

                if (string.IsNullOrEmpty(Version))
                {
                    query = $@"SELECT TOP 1 Configuration 
                           FROM [{TableNames.Configurations}] 
                           WHERE ApplicationGuid = @ApplicationGuid 
                             AND CustomerGuid = @CustomerGuid
                           ORDER BY ID DESC";
                }
                else
                {
                    query = $@"SELECT TOP 1 Configuration 
                           FROM [{TableNames.Configurations}] 
                           WHERE ApplicationGuid = @ApplicationGuid 
                             AND CustomerGuid = @CustomerGuid
                             AND Version = @Version
                           ORDER BY ID DESC; ";
                }

                using (SqlConnection connection = new(_glyderConfigurationConnectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new(query, connection))
                    {
                        command.Parameters.AddWithValue("ApplicationGuid", new SqlGuid(ggcApplicationGuid));
                        if (!string.IsNullOrEmpty(Version))
                        {
                            command.Parameters.AddWithValue("Version", new SqlString(Version));
                        }
                        command.Parameters.AddWithValue("CustomerGuid", new SqlGuid(ggcCustomerGuid));

                        XmlReader reader = command.ExecuteXmlReader();

                        if (reader.Read()) xmlDocument.Load(reader);

                        // Check if there is a result
                        if (String.IsNullOrEmpty(xmlDocument.OuterXml))
                        {
                            Exception = new Exception("Global configuration not present in database", new Exception($"ApplicationGuid = {ggcApplicationGuid}, CustomerGuid = {ggcCustomerGuid}"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Exception = ex;
            }

            return xmlDocument;
        }
    }
}
