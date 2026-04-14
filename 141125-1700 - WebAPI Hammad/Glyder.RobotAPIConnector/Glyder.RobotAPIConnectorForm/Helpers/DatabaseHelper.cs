using Glyder.RobotAPIConnector.Dtos;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Glyder.RobotAPIConnectorForm.Helpers
{
    public class DatabaseHelper
    {
        private string _connectionString;

        public DatabaseHelper()
        {
            _connectionString = Common.DBConfig.GlyderDBConfig.GetGlyderConnectionString("Glyder.Robot.StateService");
        }

        public int AddTask(TaskAddDto dto)
        {
            int taskID;

            string query = $@"INSERT 
INTO [dbo].[Tasks] 
(
    [UserId], [PDF], [FileName], [ProcessID], [Text], [OCR], [Done], [Success],
    [StartDateTime], [CustomerID], [Name], [IBAN], [VAT], [PORegex], [ProjectNrRegex],
    [ContractNrRegex], [CustomRegex1], [CustomRegex2], [CustomRegex3], [Administration],
    [EmailAddress], [IsActive], [IsLive], [FileHash], [CustomerSpecific], [CreateCustomXml],
    [TaskNumber], [Retrieved]
)
OUTPUT Inserted.Id
VALUES (
    @userId, @pdf, @fileName, @processId, @text, @ocr, @done, @success, 
    @start, @customerID, @name, @iban, @vat, @poRegex, @projectNrRegex,
    @contractNrRegex, @customRegex1, @customRegex2, @customRegex3, @administration,
    @emailAddress, @isActive, @isLive, @fileHash, @customerSpecific, @createCustomXml,
    0, 0
)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters
                    command.Parameters.AddWithValue("@userId", 0);
                    command.Parameters.AddWithValue("@pdf", dto.PDF);
                    command.Parameters.AddWithValue("@fileName", dto.FileName);
                    command.Parameters.AddWithValue("@processId", dto.ProcessID);
                    command.Parameters.AddWithValue("@text", false);
                    command.Parameters.AddWithValue("@ocr", false);
                    command.Parameters.AddWithValue("@done", false);
                    command.Parameters.AddWithValue("@success", false);
                    command.Parameters.AddWithValue("@start", DateTime.Now);
                    command.Parameters.AddWithValue("@customerID", dto.CustomerID);
                    command.Parameters.AddWithValue("@name", dto.Name);
                    command.Parameters.AddWithValue("@iban", dto.IBAN);
                    command.Parameters.AddWithValue("@vat", dto.VAT);
                    command.Parameters.AddWithValue("@poRegex", dto.PORegex);
                    command.Parameters.AddWithValue("@projectNrRegex", dto.ProjectNrRegex);
                    command.Parameters.AddWithValue("@contractNrRegex", dto.ContractNrRegex);
                    command.Parameters.AddWithValue("@customRegex1", dto.CustomRegex1);
                    command.Parameters.AddWithValue("@customRegex2", dto.CustomRegex2);
                    command.Parameters.AddWithValue("@customRegex3", dto.CustomRegex3);
                    command.Parameters.AddWithValue("@administration", dto.Administration);
                    command.Parameters.AddWithValue("@emailAddress", dto.EmailAddress);
                    command.Parameters.AddWithValue("@isActive", dto.IsActive);
                    command.Parameters.AddWithValue("@isLive", dto.IsLive);
                    command.Parameters.AddWithValue("@fileHash", dto.FileHash);
                    command.Parameters.AddWithValue("@customerSpecific", dto.CustomerSpecific);
                    command.Parameters.AddWithValue("@createCustomXml", dto.CreateCustomXml);

                    taskID = Convert.ToInt32(command.ExecuteScalar());
                }
                connection.Close();
            }

            // Add PDF to Originals table in Glyder.Robot.StateService.Pdf database
            // Note: PDF is only added if database and table exist
            query = $@"
if db_id(N'Glyder.Robot.StateService.Pdf') is not null
begin
  if Object_ID(N'dbo.[Originals]') is not null 
  begin
    INSERT INTO [Glyder.Robot.StateService.Pdf].[dbo].[Originals] ([TaskID], [Pdf]) VALUES (@taskID, @pdf)
  end
end
";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters
                    command.Parameters.AddWithValue("@taskID", taskID);
                    command.Parameters.AddWithValue("@pdf", dto.PDF);

                    command.ExecuteNonQuery();
                }
                connection.Close();
            }

            return taskID;
        }

        public void AddFirstTaskTrail(int taskID)
        {
            string query = @"
-- Variables
declare @processID int
declare @stateID int
declare @info nvarchar(max)

-- Find current process ID
select @processID = ProcessID from Tasks where Id = @taskId

-- Find first state ID for found process ID
select @stateID = [StateID], @info = Info from dbo.[ProcessConfigurations] where [ProcessID] = @processID and [First] = 1

insert into [dbo].[TaskTrails] 
  ([TaskID], [StateID], [Done], [Success], [Retries], [Disabled], [Imported], [Info], [UserId])
values
  (@taskId, @stateID, 0, 0, 0, 0, 0, @info, 0)
";
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add parameters
                    command.Parameters.AddWithValue("@taskID", taskID);

                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }
    }
}
