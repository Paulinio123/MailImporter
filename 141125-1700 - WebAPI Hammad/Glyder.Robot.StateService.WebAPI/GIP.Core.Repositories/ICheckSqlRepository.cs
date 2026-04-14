using GIP.Core.DataModels.Entities;
using GIP.Core.DataModels.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIP.Core.Repositories
{
    public interface ICheckSqlRepository : IBaseSqlRepository<Check>, ISqlRepository<Check>
    {
        Task<List<Check>> ListAllAsync();
        Task<List<Check>> ListAllowedAsync(CheckType CheckType);
        Task<Check> GetIsAllowedAsync(string Name, CheckType CheckType);
        Task<Check> SetIsAllowedAsync(string Name, bool Allowed, CheckType CheckType);
    }
}
