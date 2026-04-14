using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIP.Core.Repositories
{
    public interface ITaskSqlRepository :
        IBaseSqlRepository<DataModels.Entities.Task>,
        ISqlRepository<DataModels.Entities.Task>
    {
        Task<DataModels.Entities.Task> FindByTaskIdAsync(int taskId, int? userId = null);
        Task<List<DataModels.Entities.Task>> ListOpenAsync(int? userId = null);
        Task<List<DataModels.Entities.Task>> ListFinishedAsync(int? userId = null);
        Task<DataModels.Entities.Task> CheckHashAsync(string md5Hash, DateTime startDate, DateTime endDate);
    }
}
