using GIP.Core.DataModels.Entities;
using GIP.Core.Repositories.Factories.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIP.Core.Repositories.Implementation
{
    public class ProcessConfigurationSqlRepository : BaseSqlRepository<ProcessConfiguration>, IProcessConfigurationSqlRepository
    {
        private const string selectQuery = "select * from [Glyder.Robot.StateService].[dbo].[ProcessConfigurations] ";

        public ProcessConfigurationSqlRepository(IConnectionStringFactory factory)
            : base("ProcessConfigurations", factory.Create())
        {

        }

        public async Task<ProcessConfiguration> FindByProcessIdAsync(int processId)
        {
            var sql = $"{selectQuery} where [ProcessId] = @ProcessId and [First] = 1 and [Enabled] = 1;";

            using (var command = GetCommandWithParameters(
                sql,
                new Dictionary<string, object> {
                    { "ProcessId", processId }
                }
                ))
            {
                return await FindAsync(command);
            }
        }
    }
}
