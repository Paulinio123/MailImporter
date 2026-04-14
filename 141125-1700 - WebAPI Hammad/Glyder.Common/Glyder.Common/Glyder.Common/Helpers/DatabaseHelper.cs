using Glyder.Common.DBConfig;
using Glyder.Common.Names;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Glyder.Common.Helpers
{
    public static class DatabaseHelper
    {
        /// <summary>
        /// DTO for GetDataTable
        /// </summary>
        public class DataTableResult
        {
            public DataTable DataTable { get; set; } = new();
            public bool Success { get; set; }
            public Exception Exception { get; set; }
        }
        /// <summary>
        /// Checks if a MS Sql database exists
        /// </summary>
        public static bool CheckSqlDatabaseExists(string connectionString, string databaseName)
        {
            // TODO: try/catch
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand($"SELECT db_id('{databaseName}')", connection))
                {
                    connection.Open();
                    bool dbExists = (command.ExecuteScalar() != DBNull.Value);
                    connection.Close();

                    return dbExists;
                }
            }
        }

        /// <summary>
        /// Executes a select query to fill a datatable and returns a DataTableResult. 
        /// <para>The DataTableResult contains the DataTable, a Success boolean and an ErrorMessage if applicable.</para>
        /// <para>If the query was successful then the DataTable will be filled with data, Success will be true and ErrorMessage will be null.</para>
        /// <para>If the query failed then the DataTable will be an empty datatable, Success will be false and ErrorMessage will contain the exception message.</para>
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        public static DataTableResult GetDataTable(string connectionString, string query)
        {
            DataTableResult result = new();

            try
            {
                using (SqlConnection connection = new(connectionString))
                {
                    using (SqlCommand command = new(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            connection.Open();
                            adapter.Fill(result.DataTable);
                            result.Success = true;
                            connection.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Exception = ex;
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Database"></param>
        /// <returns></returns>
        public static string GetLatestGlyderDatabase(string Database)
        {
            string result = null;

            try
            {
                // Note: Parameter Database is reserved for future use
                // See getLatestIndexDBAndCreateIfNotExistsOrFull in DatabaseHelper.cs of project AlchemyToGlyder

                string connectionString = GlyderDBConfig.GetGlyderConnectionString(DatabaseNames.Master);
                string selectQuery = "SELECT TOP 1 [Name] FROM master.dbo.sysdatabases WHERE NAME LIKE '%GlyderIndex%' ORDER BY dbid desc";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(selectQuery, connection))
                    {
                        connection.Open();

                        object name = command.ExecuteScalar();
                        if (name != null)
                        {
                            result = name.ToString();
                        }

                        connection.Close();
                    }
                }
            }
#pragma warning disable CS0168
            catch (Exception)
            {
                // Logging
            }
#pragma warning restore CS0168
            return result;
        }
    }
}
