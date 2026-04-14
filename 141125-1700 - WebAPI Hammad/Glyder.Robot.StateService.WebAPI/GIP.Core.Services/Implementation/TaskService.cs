using GIP.Core.DataAccess.Migrations;
using GIP.Core.DataModels.Entities;
using GIP.Core.Repositories;
using GIP.Core.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Task = GIP.Core.DataModels.Entities.Task;

namespace GIP.Core.Services.Implementation
{
    public class TaskService : BaseService, ITaskService
    {
        private readonly ITaskSqlRepository taskRepository;
        private readonly IOriginalSqlRepository originalRepository;
        private readonly IProcessConfigurationSqlRepository processConfigurationSqlRepository;
        private readonly ITaskTrailSqlRepository taskTrailSqlRepository;

        private readonly IRepository<User> _userRepository;
        private readonly ILogger<TaskService> _logger;

        private LogMemoryUsage _logMemoryUsage;

        public int UserId { get; set; }

        public TaskService(
            ITaskSqlRepository taskRepository,
            IOriginalSqlRepository originalRepository,
            IProcessConfigurationSqlRepository processConfigurationSqlRepository,
            ITaskTrailSqlRepository taskTrailSqlRepository,
            IRepository<User> userRepository,
            ILogger<TaskService> logger,
            IConfiguration configuration,
            AutoMapper.IMapper mapper) : base(mapper)
        {
            this.taskRepository = taskRepository;
            this.originalRepository = originalRepository;
            this.processConfigurationSqlRepository = processConfigurationSqlRepository;
            this.taskTrailSqlRepository = taskTrailSqlRepository;
            _userRepository = userRepository;

            _logger = logger;
            _logMemoryUsage = configuration
                .GetSection("LogMemoryUsage")
                ?.Get<LogMemoryUsage>();
        }

        public async Task<AddTaskResponse> AddTaskAsync(AddTaskRequest request)
        {
            LogMemoryUsage($"AddTaskAsync (start)");

            var task = new Task
            {
                UserId = UserId,
                //TaskNumber = request.TaskNumber,
                PDF = request.PDF,
                FileName = request.FileName,
                ClassificationID = null,
                ProcessID = request.ProcessID,
                Text = false,
                OCR = false,
                Done = false,
                Success = false,
                StartDateTime = DateTime.Now,
                EndDateTime = null,
                Xml = null,
                CustomerID = request.CustomerID,
                Name = request.Name,
                IBAN = request.IBAN,
                VAT = request.VAT,
                PORegex = request.PORegex,
                ProjectNrRegex = request.ProjectNrRegex,
                ContractNrRegex = request.ContractNrRegex,
                CustomRegex1 = request.CustomRegex1,
                CustomRegex2 = request.CustomRegex2,
                CustomRegex3 = request.CustomRegex3,
                Administration = request.Administration,
                EmailAddress = request.EmailAddress,
                IsActive = request.IsActive,
                IsLive = request.IsLive,
                FileHash = request.FileHash,
                CustomerSpecific = request.CustomerSpecific,
                CreateCustomXml = request.CreateCustomXml,
                SenderMailAddress = request.SenderMailAddress,
            };

            task = await taskRepository.AddAsync(task).ConfigureAwait(false);

            // Add the original pdf to a separate database, if a document was passed
            // Although there are approaches to do this with EF6, this project is not setup in the same way, therefore 
            // the original pdf is saved using old-skool sql.
            if (request.PDF != null && request.PDF.Length > 0)
            {
                var original = new Original
                {
                    TaskId = task.Id,
                    Pdf = request.PDF
                };

                await originalRepository.AddAsync(original, returnInsertedId: false).ConfigureAwait(false);

                _logger.LogInformation($"Added document to database Glyder.Robot.StateService.Pdf, table Originals with TaskID {task.Id}.", task);
            }

            // Check if there is process configuration
            var processConfiguration = await processConfigurationSqlRepository
                   .FindByProcessIdAsync(request.ProcessID)
                   .ConfigureAwait(false);

            if (processConfiguration == null)
            {
                LogMemoryUsage($"AddTaskAsync (exit: no processconfiguration)");
                return null;
            }

            // Add tasktrail if needed
            // If no document was passed then no processing is needed and hence no tasktrail needs to be added. The task is solely added for counting ticks.
            if (request.PDF != null && request.PDF.Length > 0)
            {
                TaskTrail taskTrail = new TaskTrail
                {
                    UserId = UserId,
                    TaskID = task.Id,
                    StateID = processConfiguration.StateID,
                    Info = processConfiguration.Info
                };

                taskTrail = await taskTrailSqlRepository.AddAsync(taskTrail);

                _logger.LogInformation($"Added Task with Id {task.Id} and created a TaskTrail with Id {taskTrail.Id}", task);
            }
            else
            {
                // No PDF, the task was added for the purpose of counting ticks only. Therefore no processing is needed and no tasktrail is necessary.
                _logger.LogInformation($"Added Task with Id {task.Id} without document. Task only added for purpose of counting ticks, no processing needed (hence no tasktrail added).", task);
            }

            GC.Collect();

            LogMemoryUsage($"AddTaskAsync (end)");

            return Mapper.Map<AddTaskResponse>(task);
        }

        public async Task<GetTaskResponse> GetTaskAsync(int taskId, bool mustCheckUserId)
        {
            LogMemoryUsage($"GetTaskAsync (start)");

            // Admin user: always allowed
            var task = await taskRepository
                .FindByTaskIdAsync(taskId, mustCheckUserId ? UserId : (int?)null)
                .ConfigureAwait(false);

            if (task == null)
            {
                LogMemoryUsage($"GetTaskAsync (exit: not found or unauthorized)");
                return null;
            }

            GetTaskResponse response = Mapper.Map<GetTaskResponse>(task);

            GC.Collect();

            LogMemoryUsage($"GetTaskAsync (end)");
            return response;
        }

        public async Task<GetTaskSimpleResponse> GetTaskSimpleAsync(int taskId, bool mustCheckUserId)
        {
            LogMemoryUsage($"GetTaskSimpleAsync (start)");

            var task = await taskRepository
                .FindByTaskIdAsync(taskId, mustCheckUserId ? UserId : (int?)null)
                .ConfigureAwait(false);

            if (task == null)
            {
                LogMemoryUsage($"GetTaskSimpleAsync (exit: not found or unauthorized)");
                return null;
            }

            GetTaskSimpleResponse response = Mapper.Map<GetTaskSimpleResponse>(task);

            GC.Collect();

            LogMemoryUsage($"GetTaskSimpleAsync (end)");
            return response;
        }

        public async Task<GetTaskResultXmlResponse> GetTaskResultXmlAsync(int taskId, bool mustCheckUserId)
        {
            LogMemoryUsage($"GetTaskResultXmlAsync (start)");

            var task = await taskRepository.FindByTaskIdAsync(taskId, mustCheckUserId ? UserId : (int?)null);

            if (task == null)
            {
                LogMemoryUsage($"GetTaskResultXmlAsync (exit: not found or unauthorized)");
                return null;
            }

            // Return the result xml (which is either the regular robot xml or a custom xml) as ResultXml.
            // If ResultXml contains custom xml, then field Xml is set with robot xml.
            // If ResultXml is the same as the robot xml, then field Xml is left blank to save data.
            GetTaskResultXmlResponse result = new GetTaskResultXmlResponse //task.Map<Task, GetTaskResultXmlResponse>();
            {
                Id = task.Id,
                Xml = (task.CreateCustomXml && task.CustomXml != null) ? task.Xml : null, // No custom xml, then don't return robot xml here... the robot xml will be present in ResultXml instead.
                ResultXml = (task.CreateCustomXml && task.CustomXml != null) ? task.CustomXml : task.Xml
            };

            LogMemoryUsage($"GetTaskResultXmlAsync (end)");

            GC.Collect();

            return result;
        }

        public async Task<GetTaskXmlResponse> GetTaskXmlAsync(int taskId, bool mustCheckUserId)
        {
            LogMemoryUsage($"GetTaskXmlAsync (start)");

            var task = await taskRepository.FindByTaskIdAsync(taskId, mustCheckUserId ? UserId : (int?)null);

            if (task == null)
            {
                LogMemoryUsage($"GetTaskXmlAsync (exit: not found or unauthorized)");
                return null;
            }

            LogMemoryUsage($"GetTaskXmlAsync (end)");

            GC.Collect();

            return Mapper.Map<GetTaskXmlResponse>(task);
        }

        public async Task<GetTaskInternalXmlResponse> GetTaskInternalXmlAsync(int taskId, bool mustCheckUserId)
        {
            LogMemoryUsage($"GetTaskInternalXmlAsync (start)");

            var task = await taskRepository.FindByTaskIdAsync(taskId, mustCheckUserId ? UserId : (int?)null);

            if (task == null)
            {
                LogMemoryUsage($"GetTaskInternalXmlAsync (exit: not found or unauthorized)");
                return null;
            }

            LogMemoryUsage($"GetTaskInternalXmlAsync (end)");

            GC.Collect();

            return Mapper.Map<GetTaskInternalXmlResponse>(task);
        }

        public async Task<SetTaskRetrievedResponse> SetRetrievedAsync(int taskId)
        {
            LogMemoryUsage($"SetRetrievedAsync (start)");

            var task = await taskRepository.FindByTaskIdAsync(taskId);

            if (task == null)
            {
                LogMemoryUsage($"SetRetrievedAsync (exit: not found or unauthorized)");
                return null;
            }

            task.Retrieved = true;

            await taskRepository.UpdateAsync(task);

            LogMemoryUsage($"SetRetrievedAsync (end)");

            GC.Collect();

            return new SetTaskRetrievedResponse
            {
                Id = taskId,
                Success = true
            };
        }

        public async Task<List<int>> ListOpenAsync(bool mustCheckUserId)
        {
            LogMemoryUsage($"ListOpenAsync (start)");

            var taskList = await taskRepository
                 .ListOpenAsync(mustCheckUserId ? UserId : (int?)null)
                 .ConfigureAwait(false);

            GC.Collect();

            LogMemoryUsage($"ListOpenAsync (end)");

            return taskList
                .Select(x => x.Id)
                .ToList();
        }

        public async Task<List<int>> ListFinishedAsync(bool mustCheckUserId)
        {
            LogMemoryUsage($"ListFinishedAsync (start)");

            var taskList = await taskRepository
                 .ListFinishedAsync(mustCheckUserId ? UserId : (int?)null)
                 .ConfigureAwait(false);

            LogMemoryUsage($"ListFinishedAsync (end)");

            GC.Collect();

            return taskList
                .Select(x => x.Id)
                .ToList();
        }

        public async Task<bool> DeleteAsync(int taskId, bool mustCheckUserId)
        {
            LogMemoryUsage($"DeleteAsync (start)");

            var task = await taskRepository
                                .FindByTaskIdAsync(taskId, mustCheckUserId ? UserId : (int?)null)
                                .ConfigureAwait(false);

            User user = await _userRepository.FindByIdAsync(UserId).ConfigureAwait(false);

            if (task == null)
            {
                LogMemoryUsage($"DeleteAsync (exit: not found or unauthorized)");
                return false;
            }

            // Cleanup TaskTrail for Task
            await taskTrailSqlRepository.RemoveByTaskIdAsync(taskId).ConfigureAwait(false); ;

            // Cleanup Task
            if (task.RequiresConfig)
            {
                task.RemoveTask = true;

                await taskRepository.UpdateAsync(task).ConfigureAwait(false);
            }

            GC.Collect();

            LogMemoryUsage($"DeleteAsync (end)");

            return true;
        }

        public async Task<GetTaskResponse> CheckHashAsync(string md5Hash, int interval)
        {
            LogMemoryUsage($"CheckHashAsync (start)");

            var dateTime = DateTime.Now.AddMinutes(-interval);

            var task = await taskRepository
                 .CheckHashAsync(md5Hash, dateTime, DateTime.Now)
                 .ConfigureAwait(false);

            if (task == null)
            {
                LogMemoryUsage($"CheckHashAsync (exit: not found)");
                return null;
            }

            LogMemoryUsage($"CheckHashAsync (end)");

            GC.Collect();

            return Mapper.Map<GetTaskResponse>(task);
        }

        private void LogMemoryUsage(string MethodName)
        {
            if (!_logMemoryUsage.Enabled.Equals("true", StringComparison.InvariantCultureIgnoreCase))
                return;

            var c = Process.GetCurrentProcess();

            string message = $@"{DateTime.Now} TaskService - {MethodName}: Mem Usage (Working Set): {c.WorkingSet64 / 1024} K | VM Size (Private Bytes): {c.PagedMemorySize64 / 1024} K | GC TotalMemory: {GC.GetTotalMemory(true)} bytes";

            string fileName = _logMemoryUsage.Path;

            File.AppendAllText(fileName, message + Environment.NewLine);
        }
    }
}
