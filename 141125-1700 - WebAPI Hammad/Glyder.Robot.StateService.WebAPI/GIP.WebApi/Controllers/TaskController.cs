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

namespace GIP.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : BaseController
    {
        private readonly ITaskService _taskService;
        private readonly IAuthService _authService;
        private readonly int _interval;
        private LogMemoryUsage _logMemoryUsage;

        public TaskController(
            IHttpContextAccessor httpContextAccessor,
            ITaskService taskService,
            IAuthService authService,
            IConfiguration configuration)
            : base(httpContextAccessor, authService)
        {
            _taskService = taskService;
            _taskService.UserId = User?.Id ?? 0;

            _authService = authService;
            _authService.UserId = User?.Id ?? 0;

            _logMemoryUsage = configuration.GetSection("LogMemoryUsage")?.Get<LogMemoryUsage>();
            _interval = configuration.GetSection("Settings:DuplicateHashAllowedAfterMinutes")?.Get<int>() ?? 10;
        }

        /// <summary>
        /// Send a Task in the database
        /// </summary>
        /// <returns>Returns the Id that was assigned to the Task.</returns>
        /// <response code="200">Successfully added a Task to the database</response>
        //[RequireHttps]
        [HttpPost("AddTask")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<AddTaskResponse>> AddTaskAsync(AddTaskRequest request)
        {
            LogMemoryUsage($"AddTaskAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null 
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator 
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"AddTaskAsync (exit: unauthorized)");
                return Unauthorized();
            }

            if (request == null) //  || request.PDF == null
            {
                LogMemoryUsage($"AddTaskAsync (exit: no content)");
                return NoContent();
            }

            // Check request data
            if (string.IsNullOrWhiteSpace(request.IBAN))
            {
                LogMemoryUsage($"AddTaskAsync (exit: invalid request data: IBAN)");
                object anonObject = new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    title = "Bad Request",
                    status = 400,
                    message = "IBAN cannot be empty"
                };
                return BadRequest(anonObject);
            }
            if (string.IsNullOrWhiteSpace(request.VAT))
            {
                LogMemoryUsage($"AddTaskAsync (exit: invalid request data: VAT)");
                object anonObject = new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    title = "Bad Request",
                    status = 400,
                    message = "VAT cannot be empty"
                };
                return BadRequest(anonObject);
            }
            if (string.IsNullOrWhiteSpace(request.PORegex))
            {
                LogMemoryUsage($"AddTaskAsync (exit: invalid request data: PORegEx)");
                object anonObject = new {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    title = "Bad Request",
                    status = 400,
                    message = "PORegEx cannot be empty"
                };
                return BadRequest(anonObject);
            }

            // Actually send the task to the database
            LogMemoryUsage($"AddTaskAsync (end)");
            return await _taskService.AddTaskAsync(request);
        }

        /// <summary>
        /// Retrieves a Task.
        /// </summary>
        /// <returns>Returns a Task in its current state.</returns>
        /// <response code="200">Successfully retrieved the Task.</response>
        /// <response code="404">Task could not be found.</response>
        //[RequireHttps]
        [HttpGet("{TaskId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<GetTaskResponse>> GetTaskAsync(int TaskId)
        {
            LogMemoryUsage($"GetTaskAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"GetTaskAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            var response = await _taskService.GetTaskAsync(TaskId, mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"GetTaskAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"GetTaskAsync (end)");
            return response;
        }

        /// <summary>
        /// Retrieves a Task without the pdf.
        /// </summary>
        /// <returns>Returns a Task in its current state, without the pdf.</returns>
        /// <response code="200">Successfully retrieved the Task.</response>
        /// <response code="404">Task could not be found.</response>
        //[RequireHttps]
        [HttpGet("{TaskId}/simple")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<GetTaskSimpleResponse>> GetTaskSimpleAsync(int TaskId)
        {
            LogMemoryUsage($"GetTaskSimpleAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"GetTaskSimpleAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            var response = await _taskService.GetTaskSimpleAsync(TaskId, mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"GetTaskSimpleAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"GetTaskSimpleAsync (end)");
            return response;
        }

        /// <summary>
        /// Retrieves result xml of a Task. This either is the robot xml (field Xml) or a converted xml (field CustomXml).
        /// </summary>
        /// <returns>Returns an xml.</returns>
        /// <response code="200">Successfully retrieved the Task.</response>
        /// <response code="404">Task could not be found.</response>
        //[RequireHttps]
        [HttpGet("{TaskId}/resultxml")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<GetTaskResultXmlResponse>> GetTaskResultXmlAsync(int TaskId)
        {
            LogMemoryUsage($"GetTaskXmlAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"GetTaskXmlAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            var response = await _taskService.GetTaskResultXmlAsync(TaskId, mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"GetTaskXmlAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"GetTaskXmlAsync (end)");
            return response;
        }

        /// <summary>
        /// Retrieves xml of a Task from field Xml.
        /// </summary>
        /// <returns>Returns an xml.</returns>
        /// <response code="200">Successfully retrieved the Task.</response>
        /// <response code="404">Task could not be found.</response>
        //[RequireHttps]
        [HttpGet("{TaskId}/xml")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<GetTaskXmlResponse>> GetTaskXmlAsync(int TaskId)
        {
            LogMemoryUsage($"GetTaskXmlAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"GetTaskXmlAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            var response = await _taskService.GetTaskXmlAsync(TaskId, mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"GetTaskXmlAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"GetTaskXmlAsync (end)");
            return response;
        }

        /// <summary>
        /// Retrieves the internal xml of a Task.
        /// </summary>
        /// <returns>Returns a Task in its current state.</returns>
        /// <response code="200">Successfully retrieved the Task.</response>
        /// <response code="404">Task could not be found.</response>
        //[RequireHttps]
        [HttpGet("{TaskId}/internalxml")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<GetTaskInternalXmlResponse>> GetTaskInternalXmlAsync(int TaskId)
        {
            LogMemoryUsage($"GetTaskInternalXmlAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"GetTaskInternalXmlAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            var response = await _taskService.GetTaskInternalXmlAsync(TaskId, mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"GetTaskInternalXmlAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"GetTaskInternalXmlAsync (end)");
            return response;
        }

        /// <summary>
        /// Gets a list of TaskIDs of new Tasks and Tasks currently being processed.
        /// Note: An administrator gets all available TaskIDs, a customer gets only TaskIDs for Tasks uploaded by customer.
        /// </summary>
        /// <returns>Returns a list of TaskIDs. Retrieve Tasks one by one with the GetTaskAsync() method.</returns>
        /// <response code="200">Successfully returned a list of TaskIDs.</response>
        //[RequireHttps]
        [HttpGet("list-open")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<List<int>>> ListOpenAsync()
        {
            LogMemoryUsage($"ListOpenAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"ListOpenAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);
            
            var response = await _taskService.ListOpenAsync(mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"ListOpenAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"ListOpenAsync (end)");

            return response;
        }

        /// <summary>
        /// Gets a list of TaskIDs of Tasks that were processed.
        /// Note: An administrator gets all available TaskIDs, a customer gets only TaskIDs for Tasks uploaded by customer.
        /// </summary>
        /// <returns>Returns a list of TaskIDs. Retrieve Tasks one by one with the GetTaskAsync() method.</returns>
        /// <response code="200">Successfully returned a list of TaskIDs.</response>
        //[RequireHttps]
        [HttpGet("list-finished")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<List<int>>> ListFinishedAsync()
        {
            LogMemoryUsage($"ListFinishedAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"ListFinishedAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            var response = await _taskService.ListFinishedAsync(mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"ListFinishedAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"ListFinishedAsync (end)");
            return response;
        }

        /// <summary>
        /// Gets a list of TaskIDs of Tasks that were processed and have CustomXml created
        /// Note: An administrator gets all available TaskIDs, a customer gets only TaskIDs for Tasks uploaded by customer.
        /// </summary>
        /// <returns>Returns a list of TaskIDs. Retrieve Tasks one by one with the GetTaskAsync() method.</returns>
        /// <response code="200">Successfully returned a list of TaskIDs.</response>
        //[RequireHttps]
        [HttpGet("list-finished-customxml")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<List<int>>> ListFinishedCustomXmlAsync()
        {
            LogMemoryUsage($"ListFinishedCustomXmlAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"ListFinishedCustomXmlAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            var response = await _taskService.ListFinishedAsync(mustCheckUserId);

            if (response == null)
            {
                LogMemoryUsage($"ListFinishedCustomXmlAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"ListFinishedCustomXmlAsync (end)");
            return response;
        }

        /// <summary>
        /// Deletes a Task.
        /// </summary>
        /// <param name="TaskId"></param>
        /// <returns></returns>
        /// <response code="200">Successfully deleted the Task.</response>
        /// <response code="404">Task could not be found.</response>
        //[RequireHttps]
        [HttpDelete("{TaskId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteAsync(int TaskId)
        {
            LogMemoryUsage($"DeleteAsync (start)");

            // Check if user is of type Administrator or Customer
            int currentUserId = _authService.UserId;
            User currentUser = await _authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator
                && currentUser.UserType != Core.DataModels.Enums.UserType.Customer)
            {
                LogMemoryUsage($"DeleteAsync (exit: unauthorized)");
                return Unauthorized();
            }

            bool mustCheckUserId = (currentUser.UserType == Core.DataModels.Enums.UserType.Customer);

            // Actually delete the template or mark it to be deleted if a configuration is required first
            if (!await _taskService.DeleteAsync(TaskId, mustCheckUserId))
            {
                LogMemoryUsage($"DeleteAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"DeleteAsync (end)");
            return Ok();
        }

        /// <summary>
        /// Used for marking a task as retrieved by the client application (ie. SMI). Configuration will (in future) determine what to do next.
        /// </summary>
        /// <param name="TaskId">ID of the job</param>
        /// <returns></returns>
        [HttpPost("{TaskId}/retrieved")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<SetTaskRetrievedResponse>> SetRetrievedAsync(int TaskId)
        {
            LogMemoryUsage($"SetRetrievedAsync (start)");

            var response = await _taskService.SetRetrievedAsync(TaskId);

            if (response == null)
            {
                LogMemoryUsage($"SetRetrievedAsync (exit: not found)");
                return NotFound();
            }

            LogMemoryUsage($"SetRetrievedAsync (end)");
            return response;
        }

        /// <summary>
        /// Checks an MD5 hash for a file to be added in the last X minutes (default: 60)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("CheckHash")]
        [AllowAnonymous]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<int>> CheckHashAsync(CheckFileHashRequest request)
        {
            LogMemoryUsage($"CheckHashAsync (start)");

            var response = await _taskService.CheckHashAsync(request.FileHash, _interval);

            if (response == null)
            {
                LogMemoryUsage($"CheckHashAsync (exit: not found)");

                return 0;
            }

            LogMemoryUsage($"CheckHashAsync (end)");

            return response.Id;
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
