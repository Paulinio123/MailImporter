using GIP.Core.DataModels.Entities;
using GIP.Core.DataModels.Enums;
using GIP.Core.Repositories;
using GIP.Core.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace GIP.Core.Services.Implementation
{
    public class CheckService : BaseService, ICheckService
    {
        private readonly ICheckSqlRepository checkSqlRepository;

        private readonly IRepository<User> _userRepository;
        private readonly ILogger<TaskService> _logger;

        private LogMemoryUsage _logMemoryUsage;

        public int UserId { get; set; }

        public CheckService(
            ICheckSqlRepository checkSqlRepository,
            IRepository<User> userRepository,
            ILogger<TaskService> logger,
            IConfiguration configuration,
            AutoMapper.IMapper mapper) : base(mapper)
        {
            this.checkSqlRepository = checkSqlRepository;
            _userRepository = userRepository;

            _logger = logger;
            _logMemoryUsage = configuration
                .GetSection("LogMemoryUsage")
                ?.Get<LogMemoryUsage>();
        }


        public async Task<CheckResponse> GetIsAllowedAsync(string Name, CheckType CheckType)
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Admin user: always allowed
            var check = await checkSqlRepository
                .GetIsAllowedAsync(Name, CheckType)
                .ConfigureAwait(false);

            if (check == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found or unauthorized)");
                return null;
            }

            CheckResponse response = Mapper.Map<CheckResponse>(check);

            GC.Collect();

            LogMemoryUsage($"{methodName} (end)");

            return response;
        }

        public async Task<CheckResponse> SetIsAllowedAsync(string Name, bool Allowed, CheckType CheckType)
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Admin user: always allowed
            var check = await checkSqlRepository
                .SetIsAllowedAsync(Name, Allowed, CheckType)
                .ConfigureAwait(false);

            if (check == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found or unauthorized)");
                return null;
            }

            CheckResponse response = Mapper.Map<CheckResponse>(check);

            GC.Collect();

            LogMemoryUsage($"{methodName} (end)");

            return response;
        }

        public async Task<List<CheckResponse>> ListAllAsync()
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Admin user: always allowed
            var check = await checkSqlRepository
                .ListAllAsync()
                .ConfigureAwait(false);

            if (check == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found or unauthorized)");
                return null;
            }

            List<CheckResponse> response = Mapper.Map<List<CheckResponse>>(check);

            GC.Collect();

            LogMemoryUsage($"{methodName} (end)");

            return response;
        }

        public async Task<List<CheckResponse>> ListAllowedAsync(CheckType CheckType)
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Admin user: always allowed
            var check = await checkSqlRepository
                .ListAllowedAsync(CheckType)
                .ConfigureAwait(false);

            if (check == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found or unauthorized)");
                return null;
            }

            List<CheckResponse> response = Mapper.Map<List<CheckResponse>>(check);

            GC.Collect();

            LogMemoryUsage($"{methodName} (end)");

            return response;
        }

        private void LogMemoryUsage(string MethodName)
        {
            if (!_logMemoryUsage.Enabled.Equals("true", StringComparison.InvariantCultureIgnoreCase))
                return;

            var c = Process.GetCurrentProcess();

            string message = $@"{DateTime.Now} CheckService - {MethodName}: Mem Usage (Working Set): {c.WorkingSet64 / 1024} K | VM Size (Private Bytes): {c.PagedMemorySize64 / 1024} K | GC TotalMemory: {GC.GetTotalMemory(true)} bytes";

            string fileName = _logMemoryUsage.Path;

            File.AppendAllText(fileName, message + Environment.NewLine);
        }
    }
}
