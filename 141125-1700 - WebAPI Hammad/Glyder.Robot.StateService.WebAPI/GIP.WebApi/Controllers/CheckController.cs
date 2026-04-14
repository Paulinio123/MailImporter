using GIP.Core.DataModels.Entities;
using GIP.Core.Services;
using GIP.Core.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;
using System.Reflection;
using GIP.Core.DataModels.Enums;

namespace GIP.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckController : BaseController
    {
        private readonly ICheckService _checkService;
        private readonly IAuthService _authService;
        private readonly int _interval;
        private LogMemoryUsage _logMemoryUsage;

        public CheckController(
            IHttpContextAccessor httpContextAccessor,
            ICheckService checkService,
            IAuthService authService,
            IConfiguration configuration)
            : base(httpContextAccessor, authService)
        {
            _checkService = checkService;

            _authService = authService;
            _authService.UserId = User?.Id ?? 0;

            _logMemoryUsage = configuration.GetSection("LogMemoryUsage")?.Get<LogMemoryUsage>();
            _interval = configuration.GetSection("Settings:DuplicateHashAllowedAfterMinutes")?.Get<int>() ?? 10;
        }

        //[RequireHttps]
        [HttpPost("GetIsAllowed")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<CheckResponse>> GetIsAllowedAsync(CheckRequest request)
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"{methodName} (exit: unauthorized)");
                return Unauthorized();
            }

            if (request == null)
            {
                LogMemoryUsage($"{methodName} (exit: no content)");
                return NoContent();
            }

            CheckType CheckType = CheckType.None;
            Enum.TryParse(request.CheckType, out CheckType);

            var response = await _checkService.GetIsAllowedAsync(request.Name, CheckType);

            if (response == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"{methodName} (end)");
            return response;
        }

        //[RequireHttps]
        [HttpPost("SetIsAllowed")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<CheckResponse>> SetIsAllowedAsync(CheckRequest request)
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"{methodName} (exit: unauthorized)");
                return Unauthorized();
            }

            if (request == null)
            {
                LogMemoryUsage($"{methodName} (exit: no content)");
                return NoContent();
            }

            CheckType CheckType = CheckType.None;
            Enum.TryParse(request.CheckType, out CheckType);

            var response = await _checkService.SetIsAllowedAsync(request.Name, request.Allowed, CheckType);

            if (response == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"{methodName} (end)");
            return response;
        }

        //[RequireHttps]
        [HttpPost("ListAllowed")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<List<CheckResponse>>> ListAllowedAsync(CheckRequest request)
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator)
            {
                LogMemoryUsage($"{methodName} (exit: unauthorized)");
                return Unauthorized();
            }

            if (request == null)
            {
                LogMemoryUsage($"{methodName} (exit: no content)");
                return NoContent();
            }

            CheckType CheckType = CheckType.None;
            Enum.TryParse(request.CheckType, out CheckType);

            var response = await _checkService.ListAllowedAsync(CheckType);

            if (response == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"{methodName} (end)");
            return response;
        }

        //[RequireHttps]
        [HttpGet("ListAll")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<List<CheckResponse>>> ListAllAsync()
        {
            string methodName = MethodBase.GetCurrentMethod().Name;

            LogMemoryUsage($"{methodName} (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator)
            {
                LogMemoryUsage($"{methodName} (exit: unauthorized)");
                return Unauthorized();
            }

            var response = await _checkService.ListAllAsync();

            if (response == null)
            {
                LogMemoryUsage($"{methodName} (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"{methodName} (end)");
            return response;
        }

        private void LogMemoryUsage(string MethodName)
        {
            if (!_logMemoryUsage.Enabled.Equals("true", StringComparison.InvariantCultureIgnoreCase)) return;

            System.Diagnostics.Process c = System.Diagnostics.Process.GetCurrentProcess();
            string message = $@"{DateTime.Now} TaskController - {MethodName}: Mem Usage (Working Set): {c.WorkingSet64 / 1024} K | VM Size (Private Bytes): {c.PagedMemorySize64 / 1024} K | GC TotalMemory: {GC.GetTotalMemory(true)} bytes";

            string fileName = _logMemoryUsage.Path;
            System.IO.File.AppendAllText(fileName, message + Environment.NewLine);
        }
    }
}
