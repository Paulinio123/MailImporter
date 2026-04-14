using GIP.Core.DataModels.Entities;
using GIP.Core.DataModels.Enums;
using GIP.Core.Repositories.Factories.Interfaces;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace GIP.Core.Repositories.Implementation
{
    public class CheckSqlRepository : BaseSqlRepository<Check>, ICheckSqlRepository
    {
        public CheckSqlRepository(IConnectionStringFactory factory)
            : base("Checks", factory.Create())
        {

        }

        public async Task<Check> GetIsAllowedAsync(string Name, CheckType CheckType)
        {
            if (string.IsNullOrEmpty(Name))
            {
                return new Check { Id = -1, IsAllowedToSubmitConfigRequests = false, Name = "Parameter 'Name' not passed" };
            }

            string field = "";
            switch (CheckType)
            {
                case CheckType.AllowedToSubmitConfigRequests:
                    field = "IsAllowedToSubmitConfigRequests";
                    break;
                default:
                    break;
            }
            var sql = $@"
if not exists (select * from [dbo].[{TableName}] where [Name] = @Name)
begin
    insert into [dbo].[{TableName}] (Name, {field}) values (@Name, 0)
end

select top 1 [Id], [Name], {field}
from [dbo].[{TableName}] 
where [Name] = @Name
order by ID desc;";

            var parameters = new Dictionary<string, object> {
                    { "Name", Name }
            };

            using (var command = GetCommandWithParameters(sql, parameters))
            {
                return await FindAsync(command);
            }
        }

        public async Task<Check> SetIsAllowedAsync(string Name, bool Allowed, CheckType CheckType)
        {
            // Error result
            Check checkError = new Check
            {
                Id = -1,
                Name = $"Exception occurred using Name = {Name}, Allowed = {Allowed}, CheckType = {CheckType}"
            };

            // Check if Name was set... if not return a message
            if (string.IsNullOrEmpty(Name)) checkError.Name = "Parameter 'Name' not passed";

            // Set the setting
            Check check = await GetIsAllowedAsync(Name, CheckType);
            if (check == null) return checkError;

            // Change the value for the type passed
            switch (CheckType)
            {
                case CheckType.AllowedToSubmitConfigRequests:
                    check.IsAllowedToSubmitConfigRequests = Allowed;
                    break;
                default:
                    break;
            }

            return await UpdateAsync(check);
        }

        /// <summary>
        /// Gets a list of companies and booleans to indicate what is allowed or not
        /// </summary>
        /// <returns></returns>
        public async Task<List<Check>> ListAllAsync()
        {
            var sql = $@"select *
from [dbo].[{TableName}] 
order by Name";

            var parameters = new Dictionary<string, object>();

            using (var command = GetCommandWithParameters(sql, parameters))
            {
                return await ListAsync(command);
            }
        }

        /// <summary>
        /// Gets a list of companies that are allowed to submit config requests
        /// </summary>
        /// <returns></returns>
        public async Task<List<Check>> ListAllowedAsync(CheckType CheckType)
        {
            string field = "";
            switch (CheckType)
            {
                case CheckType.AllowedToSubmitConfigRequests:
                    field = "IsAllowedToSubmitConfigRequests";
                    break;
                default:
                    break;
            }
            var sql = $@"select Id, Name, {field}
from [dbo].[{TableName}] 
where {field} = 1
order by Name";

            var parameters = new Dictionary<string, object>();

            using (var command = GetCommandWithParameters(sql, parameters))
            {
                return await ListAsync(command);
            }
        }
    }
}
