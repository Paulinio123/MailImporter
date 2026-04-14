using System;
using System.Collections.Generic;
using System.Linq;

namespace GIP.WebApi.GlyderCommonClasses.Models
{
    #region ApplicationSettings
    public class ApplicationSettings
    {
        #region Model fields
        public Guid ApplicationGuid { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationDescription { get; set; }
        public string EventLogSource { get; set; }
        #endregion Model fields


        #region Validation
        internal bool IsValid { get; private set; }
        internal List<string> GetValidationErrors()
        {
            List<string> exceptions = new List<string>();

            if (ApplicationGuid.ToString() == Guid.Empty.ToString()) exceptions.Add("ApplicationGuid not set.");
            if (string.IsNullOrWhiteSpace(ApplicationName)) exceptions.Add("ApplicationName not set.");
            if (ApplicationName.Length > 255) exceptions.Add("ApplicationName exceeds the maximum length of the database field (varchar(255)).");
            if (string.IsNullOrWhiteSpace(EventLogSource)) exceptions.Add("EventLogSource not set.");

            IsValid = (!exceptions.Any());

            return exceptions;
        }
        #endregion Validation
    }
    #endregion ApplicationSettings


    #region GlyderGlobalConfiguration
    public class GlyderGlobalConfiguration
    {
        public string sqlServer { get; set; }
        public string erp { get; set; }
        public string customerName { get; set; }
        public string kcnShareLocation { get; set; }
        public Guid customerGuid { get; set; }
        public SmtpSettings smtpSettings { get; set; }
        public bool loaded { get; set; }

        public Connectionstrings connectionstrings = new Connectionstrings();
    }

    [Serializable]
    public class Connectionstrings
    {
        public string glyderConnectionstring { get; set; }
        public string glyderLoggingConnectionstring { get; set; }
        public string glyderConfigurationConnectionstring { get; set; }
        public string workflowConnectionstring { get; set; }
        public string erpConnectionstring { get; set; }
    }

    [Serializable]
    public class SmtpSettings
    {
        public string smtpServer { get; set; }
        public int smtpPort { get; set; }
        public string smtpFromAddress { get; set; }
        public string smtpFromName { get; set; }
        public string smtpLogin { get; set; }
        public string smtpPassword { get; set; }
    }
    #endregion GlyderGlobalConfiguration

    // Nog in use anymore?
    public class saveConfigurationResult
    {
        public Exception exception { get; set; }
        public Boolean success { get; set; }
    }

    // Not in use anymore?
    public class GlyderConfig
    {
        public Guid customerGuid { get; set; }
        public int applicationId { get; set; }
        public Guid applicationGuid { get; set; }
        public int version { get; set; }
        public string configurationString { get; set; }
    }
}