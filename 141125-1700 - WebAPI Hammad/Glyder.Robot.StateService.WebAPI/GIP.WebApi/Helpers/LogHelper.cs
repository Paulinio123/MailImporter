using Glyder.Common.Logging;
using Glyder.Common.Logging.Models;
using System;
//using System.Diagnostics;
using System.Reflection;

namespace GIP.WebApi.Helpers
{
    public class LogHelper
    {
        private Guid _customerGuid = Guid.Empty;
        private GlyderLogging _glyderLogging;

        public LogHelper(Guid CustomerGuid)
        {
            _customerGuid = CustomerGuid;
        }

        /// <summary>
        /// Writes information to database GlyderLogging
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="method">The method name in which the method is logged. Use System.Reflection.MethodBase.GetCurrentMethod().Name to fill in automatically.</param>
        /// <param name="severityLevel">The log level suitable for the message</param>
        public void WriteToLog(string message, string method, SeverityLevel severityLevel)
        {
            // Log if debugging or security level is either Warning or Error
            if (severityLevel == SeverityLevel.Error) // SeverityLevel.Warning
            {
                if (_glyderLogging == null) _glyderLogging = new GlyderLogging(AppSettings.ApplicationGuid, AppSettings.EventLogSource);
                _glyderLogging.SaveLog(_customerGuid, method, Assembly.GetCallingAssembly().GetName().Name, severityLevel, message);
            }
        }

        /// <summary>
        /// Saves the exception to the logging database
        /// </summary>
        /// <param name="ex">The exception to log</param>
        public void WriteErrorToLog(Exception ex)
        {
            if (ex == null) return;

            try
            {
                if (_glyderLogging == null) _glyderLogging = new GlyderLogging(AppSettings.ApplicationGuid, AppSettings.EventLogSource);
                _glyderLogging.SaveLog(_customerGuid, ex);
            }
            catch (Exception)
            {
                // For WebAPI projects, the approach is different
                // See https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/?tabs=aspnetcore2x&view=aspnetcore-3.1#eventlog
                // TODO: Add logging to the EventLog as fallback

                //using (EventLog eventLog = new EventLog("Application"))
                //{
                //    eventLog.Source = AppSettings.EventLogSource;
                //    eventLog.WriteEntry(ex.ToString(), EventLogEntryType.Error);
                //    eventLog.WriteEntry($"Exception while trying to write to the logging database:{Environment.NewLine}{ex2.ToString()}", EventLogEntryType.Error);
                //}
            }
        }

        /// <summary>
        /// Writes information to the event log
        /// </summary>
        /// <param name="message">The message to log</param>
        /// <param name="logEntryType">The log entry type: Information, Warning, Error</param>
        //public void WriteToEventLog(string message, EventLogEntryType logEntryType = EventLogEntryType.Information)
        public void WriteToEventLog(string message, object logEntryType = null)
        {
            // For WebAPI projects, the approach is different
            // See https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/?tabs=aspnetcore2x&view=aspnetcore-3.1#eventlog
            // TODO: Add logging to the EventLog as fallback

            //using (EventLog eventLog = new EventLog("Application"))
            //{
            //    eventLog.Source = AppSettings.EventLogSource;
            //    eventLog.WriteEntry(message, logEntryType);
            //}
        }
    }
}
