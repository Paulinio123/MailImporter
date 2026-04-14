using GIP.Core.DataModels.Entities;
using System.Threading.Tasks;

namespace GIP.Core.Repositories
{
    public interface IProcessConfigurationSqlRepository : IBaseSqlRepository<ProcessConfiguration>, ISqlRepository<ProcessConfiguration>
    {
        Task<ProcessConfiguration> FindByProcessIdAsync(int processId);
    }
}
