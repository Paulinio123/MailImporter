using Glyder.RobotAPIConnector.ApiClasses;
using Glyder.RobotAPIConnector.Config;

namespace Glyder.RobotAPIConnector
{
    public class GlyderRobotAPIConnector
    {
        private RuntimeConfig _runtimeConfig { get; set; }

        public GlyderRobotAPIConnector(string Url)
        {
            _runtimeConfig = new RuntimeConfig
            {
                ApiUrl = Url
            };

            // Initialize the Api classes
            Certificate = new CertificateApi(_runtimeConfig);
            DataChange = new DataChangeApi(_runtimeConfig);
            Task = new TaskApi(_runtimeConfig);
            Report = new ReportsApi(_runtimeConfig);
            Checks = new ChecksApi(_runtimeConfig);
            Users = new UsersApi(_runtimeConfig);
            AITasks = new AITasksApi(_runtimeConfig);
        }

        // Api classes
        public CertificateApi Certificate { get; set; }
        public DataChangeApi DataChange { get; set; }
        public TaskApi Task { get; set; }
        public ReportsApi Report { get; set; }
        public ChecksApi Checks { get; set; }
        public UsersApi Users { get; set; }
        public AITasksApi AITasks { get; set; }
    }
}
