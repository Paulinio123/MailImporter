using GIP.Core.DataModels.Entities;
using GIP.Core.Repositories.Factories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIP.Core.Repositories.Implementation
{
    public class TaskSqlRepository : BaseSqlRepository<DataModels.Entities.Task>, ITaskSqlRepository
    {
        public TaskSqlRepository(IConnectionStringFactory factory)
            : base("Tasks", factory.Create())
        {

        }

        public async Task<DataModels.Entities.Task> CheckHashAsync(string md5Hash, DateTime startDate, DateTime endDate)
        {
            var sql = $@"select top 1 ID 
from [dbo].[{TableName}] 
where [FileHash] = @FileHash and [StartDateTime] is not null and [StartDateTime] between @StartDate and @EndDate 
order by ID desc;";

            var parameters = new Dictionary<string, object> {
                    { "FileHash", md5Hash },
                    { "StartDate", startDate },
                    { "EndDate", endDate }
            };

            using (var command = GetCommandWithParameters(sql, parameters))
            {
                return await FindAsync(command);
            }
        }

        public async Task<DataModels.Entities.Task> FindByTaskIdAsync(int taskId, int? userId = null)
        {
            var sql = $"{SelectQuery} where [Id] = @TaskId and (@UserId is null or (@UserId is not null and [UserId] = @UserId));";

            var parameters = new Dictionary<string, object> {
                    { "TaskId", taskId },
                    { "UserId", userId }
            };

            if (!userId.HasValue)
                parameters["UserId"] = DBNull.Value;

            using (var command = GetCommandWithParameters(sql, parameters))
            {
                return await FindAsync(command);
            }
        }

        public async Task<List<DataModels.Entities.Task>> ListOpenAsync(int? userId = null)
        {
            string sql = $"select [Id] from [dbo].[{TableName}] where [Done] = 0 and (@UserId is null or (@UserId is not null and [UserId] = @UserId));";

            var parameters = new Dictionary<string, object> {
                    { "UserId", userId }
                };

            if (!userId.HasValue)
                parameters["UserId"] = DBNull.Value;

            using (var command = GetCommandWithParameters(sql, parameters))
            {
                return await ListAsync(command);
            }
        }

        public async Task<List<DataModels.Entities.Task>> ListFinishedAsync(int? userId = null)
        {
            string sql = $@"select [Id] from [dbo].[{TableName}] 
where [Done] = 1 and [Retrieved] = 0 
and (isnull([CreateCustomXml],0) = 0 or (isnull([CreateCustomXml],0) = 1 and [CustomXml] is not null) )
and (@UserId is null or (@UserId is not null and [UserId] = @UserId));";

            var parameters = new Dictionary<string, object> {
                    { "UserId", userId }
                };

            if (!userId.HasValue)
                parameters["UserId"] = DBNull.Value;

            using (var command = GetCommandWithParameters(sql, parameters))
            {
                return await ListAsync(command);
            }
        }
    }
}
