using GIP.Core.DataModels.Entities;
using Task = System.Threading.Tasks.Task;

namespace GIP.Core.Repositories
{
    public interface ITaskTrailSqlRepository : IBaseSqlRepository<TaskTrail>, ISqlRepository<TaskTrail>
    {
        Task RemoveByTaskIdAsync(int taskId);
    }
}
