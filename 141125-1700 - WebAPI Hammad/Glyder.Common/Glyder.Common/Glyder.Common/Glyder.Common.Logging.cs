using Glyder.Common.Names;
using Glyder.Common.DBConfig;
using Glyder.Common.Logging.Models;
using Glyder.Common.Logging.Names;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using Glyder.Common.Configuration.Models;
using System.Data.SqlTypes;

namespace Glyder.Common.Logging
{
    public class GlyderLogging
    {
        // Private fields
        private bool _databaseAndTablesCreated = false; // Indicates if the CreateDBAndTablesIfNotExists() method has been executed for this instance
        private string _masterConnectionString;
        private string _glyderConnectionString;
        private string _glyderLoggingConnectionString;
        public string EventLogSource { get; private set; } = EventLogNames.Glyder_Logging;
        public Guid ApplicationGuid { get; private set; }

        public GlyderLogging(Guid ApplicationGuid, string EventLogSource)
        {
            try
            {
                // Set properties
                this.ApplicationGuid = ApplicationGuid;
                if (!string.IsNullOrWhiteSpace(EventLogSource)) this.EventLogSource = EventLogSource;
                _masterConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.Master);
                _glyderConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.Glyder);
                _glyderLoggingConnectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.GlyderLogging);
            }
            catch (Exception ex)
            {
                if (!EventLog.SourceExists(this.EventLogSource))
                {
                    EventLog.CreateEventSource(this.EventLogSource, "Application");
                }

                using (EventLog eventLog = new EventLog("Application"))
                {
                    eventLog.Source = this.EventLogSource;
                    eventLog.WriteEntry(ex.ToString(), EventLogEntryType.Error);
                }
            }
        }

        /// <summary>
        /// Creates the database and tables for logging if they do not exist yet.
        /// </summary>
        public bool CreateDBAndTablesIfNotExists()
        {
            try
            {
                string createDBQuery = $@"USE [{DatabaseNames.Master}]
SET NOEXEC OFF
If(db_id(N'{DatabaseNames.GlyderLogging}') IS NULL)
BEGIN
  CREATE Database[{DatabaseNames.GlyderLogging}]
END

if exists (select 1 from sys.databases where name = '{DatabaseNames.GlyderLogging}' and recovery_model_desc != 'SIMPLE')
begin
  ALTER DATABASE [{DatabaseNames.GlyderLogging}] SET RECOVERY SIMPLE;
end

if exists (select 1 from sys.databases where name = '{DatabaseNames.GlyderLogging}' and is_auto_close_on = 1)
begin
  ALTER DATABASE [{DatabaseNames.GlyderLogging}] SET AUTO_CLOSE OFF WITH NO_WAIT;
end";

                string createTablesQuery = $@"USE [{DatabaseNames.GlyderLogging}]

                SET ANSI_NULLS ON
                SET QUOTED_IDENTIFIER ON
                SET ANSI_PADDING ON

                if OBJECT_ID('{TableNames.SeverityLevels}', 'U') IS NULL
                BEGIN

                CREATE TABLE [dbo].[{TableNames.SeverityLevels}](
	                [ID] [int] NULL,
	                [Name] [nvarchar](255) NULL
                ) ON [PRIMARY]
                
                INSERT [{TableNames.SeverityLevels}] ([ID], [Name]) VALUES (1, N'Information')
                INSERT [{TableNames.SeverityLevels}] ([ID], [Name]) VALUES (2, N'Debug')
                INSERT [{TableNames.SeverityLevels}] ([ID], [Name]) VALUES (3, N'Error')
                INSERT [{TableNames.SeverityLevels}] ([ID], [Name]) VALUES (4, N'Critical')
                
                END

                if OBJECT_ID('{TableNames.Customers}', 'U') IS NULL
                BEGIN

                CREATE TABLE [dbo].[{TableNames.Customers}](
	                [Guid] [uniqueidentifier] NOT NULL,
	                [Customer] [varchar](255) NOT NULL,
                 CONSTRAINT [PK_{TableNames.Customers}] PRIMARY KEY CLUSTERED 
                (
	                [Guid] ASC,
	                [Customer] ASC
                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                ) ON [PRIMARY]
                END

                -- If table Applications exists and it has no rows, then drop it as the ID column will not have auto-increment. The table will be recreated below.
                if OBJECT_ID('{TableNames.Applications}', 'U') IS NOT NULL
                BEGIN
                    IF NOT EXISTS(SELECT 1 FROM [{TableNames.Applications}])
                    BEGIN
                        drop table [{TableNames.Applications}]
                    END
                END

                if OBJECT_ID('{TableNames.Applications}', 'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[{TableNames.Applications}](
	                    [ID] [int] IDENTITY(1,1) NOT NULL,
	                    [GUID] [uniqueidentifier] NOT NULL,
	                    [Name] [varchar](255) NULL,
	                    [Description] nvarchar(max) null,
	                    [KeyValue1] nvarchar(255) null,
	                    [KeyValue2] nvarchar(255) null,
	                    [KeyValue3] nvarchar(255) null,
	                    [KeyValue4] nvarchar(255) null,
	                    [KeyValue5] nvarchar(255) null,
                     CONSTRAINT [PK_{TableNames.Applications}] PRIMARY KEY CLUSTERED 
                    (
	                    [ID] ASC
                    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                    ) ON [PRIMARY]
                END
                ELSE
                BEGIN
                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'GUID' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add GUID uniqueidentifier null
                    END

                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'Name' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add Name varchar(255) null
                    END

                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'Description' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add Description nvarchar(max) null
                    END

                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'KeyValue1' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add KeyValue1 nvarchar(255) null
                    END

                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'KeyValue2' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add KeyValue2 nvarchar(255) null
                    END

                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'KeyValue3' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add KeyValue3 nvarchar(255) null
                    END

                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'KeyValue4' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add KeyValue4 nvarchar(255) null
                    END

                    IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'KeyValue5' AND Object_ID = Object_ID(N'dbo.[{TableNames.Applications}]'))
                    BEGIN
                        alter table {TableNames.Applications}
                        add KeyValue5 nvarchar(255) null
                    END
                END

                if OBJECT_ID('{TableNames.Log}', 'U') IS NULL
                BEGIN
                  CREATE TABLE [dbo].[{TableNames.Log}](
	                [ID] [int] IDENTITY(1,1) NOT NULL,
	                [ApplicationGuid] [uniqueidentifier] NULL,
	                [CustomerGuid] [uniqueidentifier] NULL,
	                [Module] [varchar](255) NULL,
                    [Method] [varchar](255) NULL,
	                [SeverityLevel] [int] NULL,
	                [Message] [nvarchar](max) NULL,
	                [DateTime] [datetime] NULL,
	                [Code] [varchar](6) NULL,
	                [DayCounter] [int] NULL,
	                [AdditionalData] [xml] NULL,
	                [FirstSent] [datetime] NULL,
	                [SentCounter] [int] NULL,
	                [KeyValue1] [varchar](50) NULL,
	                [KeyValue2] [varchar](50) NULL,
	                [KeyValue3] [varchar](50) NULL,
	                [KeyValue4] [varchar](50) NULL,
	                [KeyValue5] [varchar](50) NULL,
                    CONSTRAINT [PK_{TableNames.Log}] PRIMARY KEY CLUSTERED 
                    (
	                  [ID] ASC
                    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                  ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                END
                ELSE
                BEGIN
                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'ApplicationGuid'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add ApplicationGuid uniqueidentifier null
                  END
                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'Code'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add Code varchar(6) null
                  END
                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'DayCounter'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add DayCounter int null
                  END
                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'AdditionalData'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add AdditionalData xml null
                  END
                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'FirstSent'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add FirstSent datetime null
                  END
                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'SentCounter'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add SentCounter int null
                  END

                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'KeyValue1'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add KeyValue1 [varchar](50) null
                  END

                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'KeyValue2'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add KeyValue2 [varchar](50) null
                  END

                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'KeyValue3'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add KeyValue3 [varchar](50) null
                  END

                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'KeyValue4'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add KeyValue4 [varchar](50) null
                  END

                  IF NOT EXISTS(SELECT 1 FROM sys.columns 
                          WHERE Name = N'KeyValue5'
                          AND Object_ID = Object_ID(N'dbo.[{TableNames.Log}]'))
                  BEGIN
                    alter table {TableNames.Log}
                    add KeyValue5 [varchar](50) null
                  END
                END";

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

                _databaseAndTablesCreated = true;

                return true;
            }
            catch (Exception ex)
            {
                if (!EventLog.SourceExists(this.EventLogSource))
                {
                    EventLog.CreateEventSource(this.EventLogSource, "Application");
                }

                using (EventLog eventLog = new EventLog("Application"))
                {
                    eventLog.Source = EventLogSource;
                    eventLog.WriteEntry(ex.ToString(), EventLogEntryType.Error);
                }

                return false;
            }
        }

        /// <summary>
        /// Writes a message to the logging database. 
        /// </summary>
        /// <param name="log">The object instance containing all values neccessary for writing into the logging database.</param>
        /// <returns></returns>
        public SaveLogResult SaveLog(Log log)
        {
            // Execute the create database and tables method once for this instance
            if (!_databaseAndTablesCreated)
            {
                CreateDBAndTablesIfNotExists();
            }

            string module = "<not set>";
            if (!string.IsNullOrEmpty(log.Module))
            {
                module = log.Module;
            }
            string method = "<not set>";
            if (!string.IsNullOrEmpty(log.Method))
            {
                method = log.Method;
            }

            SaveLogResult scr = new SaveLogResult();

            // Optional: key values for filtering
            string keyValue1Field = (string.IsNullOrEmpty(log.KeyValue1)) ? "": ", KeyValue1";
            string keyValue2Field = (string.IsNullOrEmpty(log.KeyValue2)) ? "" : ", KeyValue2";
            string keyValue3Field = (string.IsNullOrEmpty(log.KeyValue3)) ? "" : ", KeyValue3";
            string keyValue4Field = (string.IsNullOrEmpty(log.KeyValue4)) ? "" : ", KeyValue4";
            string keyValue5Field = (string.IsNullOrEmpty(log.KeyValue5)) ? "" : ", KeyValue5";
            string keyValue1Param = (string.IsNullOrEmpty(log.KeyValue1)) ? "" : ", @KeyValue1";
            string keyValue2Param = (string.IsNullOrEmpty(log.KeyValue2)) ? "" : ", @KeyValue2";
            string keyValue3Param = (string.IsNullOrEmpty(log.KeyValue3)) ? "" : ", @KeyValue3";
            string keyValue4Param = (string.IsNullOrEmpty(log.KeyValue4)) ? "" : ", @KeyValue4";
            string keyValue5Param = (string.IsNullOrEmpty(log.KeyValue5)) ? "" : ", @KeyValue5";
            try
            {
                string insertQuery = $@"USE [{DatabaseNames.GlyderLogging}]
                INSERT INTO [{TableNames.Log}] 
                ([ApplicationGuid], [CustomerGuid], [Module], [Method], [SeverityLevel], [Message], [DateTime]{keyValue1Field}{keyValue2Field}{keyValue3Field}{keyValue4Field}{keyValue5Field}) 
                VALUES 
                (@applicationGuid, @customerGuid,@module, @method, @severityLevel, @message, @dateTime{keyValue1Param}{keyValue2Param}{keyValue3Param}{keyValue4Param}{keyValue5Param})";
                int numberOfRowsAffected = 0;

                using (SqlConnection connection = new(_glyderLoggingConnectionString))
                {
                    using (SqlCommand command = new(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@applicationGuid", this.ApplicationGuid);
                        command.Parameters.AddWithValue("@customerGuid", log.CustomerGuid.ToString());
                        command.Parameters.AddWithValue("@module", module);
                        command.Parameters.AddWithValue("@method", method);
                        command.Parameters.AddWithValue("@severityLevel", (int)log.SeverityLevel);
                        command.Parameters.AddWithValue("@message", log.Message);
                        command.Parameters.AddWithValue("@dateTime", log.DateTime.ToString("yyyy-MM-dd HH:mm:ss"));

                        // Optional key value parameters for filtering
                        if (!string.IsNullOrEmpty(log.KeyValue1)) command.Parameters.AddWithValue("@KeyValue1", log.KeyValue1);
                        if (!string.IsNullOrEmpty(log.KeyValue2)) command.Parameters.AddWithValue("@KeyValue2", log.KeyValue2);
                        if (!string.IsNullOrEmpty(log.KeyValue3)) command.Parameters.AddWithValue("@KeyValue3", log.KeyValue3);
                        if (!string.IsNullOrEmpty(log.KeyValue4)) command.Parameters.AddWithValue("@KeyValue4", log.KeyValue4);
                        if (!string.IsNullOrEmpty(log.KeyValue5)) command.Parameters.AddWithValue("@KeyValue5", log.KeyValue5);

                        connection.Open();
                        numberOfRowsAffected = command.ExecuteNonQuery();
                        connection.Close();
                        if (numberOfRowsAffected == 1)
                        {
                            scr.Success = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!EventLog.SourceExists(this.EventLogSource))
                {
                    EventLog.CreateEventSource(this.EventLogSource, "Application");
                }
                using (EventLog eventLog = new EventLog("Application"))
                {
                    eventLog.Source = this.EventLogSource;
                    eventLog.WriteEntry(ex.ToString(), EventLogEntryType.Error);
                }

                scr.Exception = ex;
                scr.Success = false;
            }
            return scr;
        }

        /// <summary>
        /// Writes a message to the logging database. 
        /// </summary>
        /// <param name="customerGuid"></param>
        /// <param name="method">Which method raised the message?</param>
        /// <param name="module">Which module raised the message?</param>
        /// <param name="severityLevel"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public SaveLogResult SaveLog(Guid customerGuid, string method, string module, SeverityLevel severityLevel, string message, string KeyValue1 = null, string KeyValue2 = null, string KeyValue3 = null, string KeyValue4 = null, string KeyValue5 = null)
        {
            CreateDBAndTablesIfNotExists();

            SaveLogResult scr = new SaveLogResult();

            // Fill the log model
            Log logModel = new Log
            {
                CustomerGuid = customerGuid,
                DateTime = DateTime.Now,
                Method = method,
                Module = module,
                SeverityLevel = severityLevel,
                Message = message,
                KeyValue1 = KeyValue1,
                KeyValue2 = KeyValue2,
                KeyValue3 = KeyValue3,
                KeyValue4 = KeyValue4,
                KeyValue5 = KeyValue5,
            };

            // Save to the log by calling the saveLog(string glyderConnectionstring, Log log) overload
            scr = SaveLog(logModel);
            return scr;
        }

        /// <summary>
        /// Writes an exception to the logging database. 
        /// Please note that ApplicationID and CustomerGuid need to be set when creating the GlyderLogging instance.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="isCritical">Optional: use this to log the exception as critical instead of error.</param>
        /// <returns>A saveLogResult object with exception and success fields.</returns>
        public SaveLogResult SaveLog(Guid customerGuid, Exception exception, bool isCritical = false, string KeyValue1 = null, string KeyValue2 = null, string KeyValue3 = null, string KeyValue4 = null, string KeyValue5 = null)
        {
            SaveLogResult scr = new SaveLogResult();

            // Get method name and line number from exception
            StackTrace stackTrace = new StackTrace(exception);

            string methodName = "<not set>";
            try
            {
                List<StackFrame> stackFrames = stackTrace.GetFrames().ToList();
                if (stackFrames.Any())
                {
                    methodName = stackFrames[0].GetMethod().Name; // StackFrame where the exception actually occurred
                }
            }
            catch (Exception)
            {
            }

            string exceptionSource = "<not set>";
            if (exception.Source != null)
            {
                exceptionSource = exception.Source;
            }

            // Fill the log model
            Log logModel = new Log
            {
                CustomerGuid = customerGuid,
                DateTime = DateTime.Now,
                Message = exception.ToString(),
                Method = methodName,
                Module = exceptionSource,
                SeverityLevel = isCritical ? SeverityLevel.Critical : SeverityLevel.Error,
                KeyValue1 = KeyValue1,
                KeyValue2 = KeyValue2,
                KeyValue3 = KeyValue3,
                KeyValue4 = KeyValue4,
                KeyValue5 = KeyValue5,
            };

            // Save to the log by calling the saveLog(string glyderConnectionstring, Log log) overload
            scr = SaveLog(logModel);

            return scr;
        }

        /// <summary>
        /// Saves a description for any of the KeyValue columns in the Applications table of GlyderLogging
        /// </summary>
        /// <param name="Type"></param>
        /// <param name="Description"></param>
        public void SetDescription(DescriptionType Type, string Description)
        {
            try
            {
                CreateDBAndTablesIfNotExists();

                string descriptionType = Type.ToString();

                string insertQuery = $@"use [{DatabaseNames.GlyderLogging}]
update [{TableNames.Applications}] 
set [{descriptionType}] = @Description 
where GUID = @applicationGuid
";

                using (SqlConnection connection = new(_glyderLoggingConnectionString))
                {
                    using (SqlCommand command = new(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Description", Description);
                        command.Parameters.AddWithValue("@applicationGuid", this.ApplicationGuid);

                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }
            }
#pragma warning disable CS0168
            catch (Exception ex)
            {
            }
#pragma warning restore CS0168
        }

        /// <summary>
        /// Checks if application is registered. If not, register the application in the Applications table of GlyderLogging
        /// </summary>
        /// <returns></returns>
        public void RegisterApplication(ApplicationSettings applicationSettings)
        {
            try
            {
                CreateDBAndTablesIfNotExists();

                string query = $@"USE [{DatabaseNames.GlyderLogging}]
IF NOT EXISTS(SELECT 1 FROM [{TableNames.Applications}] WHERE [Guid] = @ApplicationGuid)
                              BEGIN
                                INSERT INTO [{TableNames.Applications}] 
                                    (Guid, Name, Description) 
                                    VALUES 
                                    (@ApplicationGuid, @ApplicationName, @ApplicationDescription);
                              END";

                using (SqlConnection connection = new(_glyderLoggingConnectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new(query, connection))
                    {
                        command.Parameters.AddWithValue("ApplicationGuid", new SqlGuid(applicationSettings.ApplicationGuid));
                        command.Parameters.AddWithValue("ApplicationName", new SqlString(applicationSettings.ApplicationName));
                        command.Parameters.AddWithValue("ApplicationDescription", new SqlString(applicationSettings.ApplicationDescription));
                        command.ExecuteNonQuery();
                    }
                }
            }
#pragma warning disable CS0168
            catch (Exception)
            {
            }
#pragma warning restore CS0168
        }
    }
}
