using GIP.Core.DataModels;
using GIP.Core.Repositories.Factories.Interfaces;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace GIP.Core.Repositories.Implementation
{
    public class BaseSqlRepository<T> : IBaseSqlRepository<T>, ISqlRepository<T> where T : class, IEntity, new()
    {
        private readonly string connectionString;

        public string TableName { get; }

        public string SelectQuery => $"select * from [dbo].[{TableName}] ";

        public BaseSqlRepository(string tableName, string connectionString)
        {
            this.TableName = tableName;
            this.connectionString = connectionString;
        }

        public async Task<T> AddAsync(T entity, bool returnInsertedId = true)
        {
            PropertyInfo[] propertyInfoArray = typeof(T).GetProperties();

            var dictionary = new Dictionary<string, object>();

            foreach (PropertyInfo propertyInfo in propertyInfoArray.Where(x => !x.Name.Equals("Id",StringComparison.InvariantCultureIgnoreCase)))
            {
                object propertyValue = propertyInfo.GetValue(entity);
                if (propertyValue != null)
                {
                    dictionary.Add(propertyInfo.Name, propertyValue);
                }
            }

            string insertKeys = string.Join(',', dictionary.Keys.Select(x => $"[{x}]"));
            string valueKeys = string.Join(',', dictionary.Keys.Select(x => $"@{x}"));

            string outputInsertedId = "";
            if (returnInsertedId)
            {
                outputInsertedId = "output inserted.Id";
            }

            string sql = $"insert into [dbo].[{TableName}] ({insertKeys}) {outputInsertedId} values ({valueKeys});";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    await connection.OpenAsync();

                    command.Parameters.AddRange(dictionary
                        .Select(x => new SqlParameter(x.Key, x.Value))
                        .ToArray());

                    var result = await command.ExecuteScalarAsync();

                    if (returnInsertedId)
                    {
                        entity.Id = Convert.ToInt32(result);
                    }

                    return entity;
                }
            }
        }

        public T PopulateRecord(SqlDataReader reader)
        {
            PropertyInfo[] propertyInfoArray = typeof(T).GetProperties();

            T result = new T();

            foreach (var column in reader.GetColumnSchema())
            {
                foreach (PropertyInfo propertyInfo in propertyInfoArray)
                {
                    if (propertyInfo.Name.Equals(column.ColumnName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        object value = reader[column.ColumnName];

                        propertyInfo.SetValue(result, value == DBNull.Value ? null : value);

                        break;
                    }
                }
            }

            return result;
        }

        protected SqlCommand GetCommandWithParameters(string sql, Dictionary<string, object> parameters)
        {
            SqlCommand command = new SqlCommand(sql);

            command.Parameters.AddRange(parameters
                .Select(x => new SqlParameter(x.Key, x.Value))
                .ToArray());

            return command;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            PropertyInfo[] propertyInfoArray = typeof(T).GetProperties();

            Dictionary<string, object> dictionary = new Dictionary<string, object>();

            foreach (PropertyInfo propertyInfo in propertyInfoArray)
            {
                object propertyValue = propertyInfo.GetValue(entity);
                if (propertyValue != null)
                {
                    dictionary.Add(propertyInfo.Name, propertyValue);
                }
            }

            string keys = string.Join(',', dictionary.Keys
                .Where(x => !x.Equals("Id", StringComparison.InvariantCultureIgnoreCase))
                .Select(x => $"[{x}] = @{x}"));

            string sql = $"update [dbo].[{TableName}] set {keys} where [Id] = @Id;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    await connection.OpenAsync();

                    command.Parameters.AddRange(dictionary
                        .Select(x => new SqlParameter(x.Key, x.Value))
                        .ToArray());

                    await command.ExecuteNonQueryAsync();

                    return entity;
                }
            }
        }

        private async Task<List<T>> ListAsync(SqlCommand command, bool throwExceptionWhenNotSingle)
        {
            List<T> list = new List<T>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                command.Connection = connection;

                await connection.OpenAsync();

                int recordCount = 0;

                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    if (!reader.HasRows) return list;

                    while (await reader.ReadAsync()
                            && (!throwExceptionWhenNotSingle || (throwExceptionWhenNotSingle && recordCount++ < 2)))
                        list.Add(PopulateRecord(reader));
                }

                if (recordCount == 2)
                    throw new InvalidOperationException("The input sequence contains more than one element.");
            }

            return list;
        }

        protected async Task<bool> ExecuteAsync(SqlCommand command)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                command.Connection = connection;

                await connection.OpenAsync();

                await command.ExecuteNonQueryAsync();

                return true;
            }
        }

        protected async Task<List<T>> ListAsync(SqlCommand command)
        {
            return await ListAsync(command, false);
        }

        protected async Task<T> FindAsync(SqlCommand command)
        {
            List<T> result = await ListAsync(command, true);

            return result.Count > 0 ? result[0] : null;
        }
    }
}
