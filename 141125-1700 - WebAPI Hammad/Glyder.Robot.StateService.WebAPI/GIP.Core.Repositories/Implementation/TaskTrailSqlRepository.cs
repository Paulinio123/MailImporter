using System.Collections.Generic;
using System.Threading.Tasks;
using GIP.Core.DataModels.Entities;
using GIP.Core.Repositories.Factories.Interfaces;
using Task = System.Threading.Tasks.Task;

namespace GIP.Core.Repositories.Implementation
{
    public class TaskTrailSqlRepository : BaseSqlRepository<TaskTrail>, ITaskTrailSqlRepository
    {
        private const string selectQuery = "select * from [Glyder.Robot.StateService].[dbo].[TaskTrails] ";

        public TaskTrailSqlRepository(IConnectionStringFactory factory)
            : base("TaskTrails", factory.Create())
        {
        }

        public async Task RemoveByTaskIdAsync(int taskId)
        {
            var sql = $"delete from [Glyder.Robot.StateService].[dbo].[TaskTrails] where [TaskId] = @TaskId;";

            using (var command = GetCommandWithParameters(
                sql,
                new Dictionary<string, object> {
                    { "TaskId", taskId }
                }))
            {
                await ExecuteAsync(command);
            }
        }
    }
}
