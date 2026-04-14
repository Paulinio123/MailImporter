using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services;
using GIP.Core.Services.Models;
using GIP.Core.ViewModels;
using GIP.Core.ViewModels.Dto;
using GIP.WebApi.Helpers;
using GIP.WebApi.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

// https://jasonwatmore.com/post/2018/06/26/aspnet-core-21-simple-api-for-authentication-registration-and-user-management
namespace GIP.WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseController
    {
        private readonly IAuthService authService;
        private readonly AuthenicationSettings settings;
        private LogMemoryUsage _logMemoryUsage;
        private readonly IMapper mapper;

        public UsersController(
            IHttpContextAccessor httpContextAccessor,
            IAuthService authService,
            IOptions<AuthenicationSettings> settings,
            IConfiguration configuration,
            IMapper mapper)
            : base(httpContextAccessor, authService)
        {
            this.authService = authService;
            this.settings = settings.Value;
            this.mapper = mapper;

            this.authService.UserId = User?.Id ?? 0;

            _logMemoryUsage = configuration.GetSection("LogMemoryUsage")?.Get<LogMemoryUsage>();
        }

        /// <summary>
        /// Authenticate a user (log in).
        /// Returns a token that needs to be used for further requests.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [AllowAnonymous]
        //[RequireHttps]
        [HttpPost("authenticate")]
        public async Task<IActionResult> AuthenticateAsync([FromBody]UserDto data)
        {
            LogMemoryUsage($"AuthenticateAsync (start)");

            var user = await authService.AuthenticateAsync(mapper.Map<AuthenticateInput>(data));

            if (user == null)
                return ApiErrorHelper.Unauthorized("InvalidCredentials", "Username or password is incorrect. Please try again.");

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                }),
                Expires = DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes(settings?.Secret ?? "")),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // return basic user info (without password) and token to store client side
            LogMemoryUsage($"AuthenticateAsync (end)");
            return Ok(new
            {
                user.Id,
                user.Username,
                Token = tokenString
            });
        }

        /// <summary>
        /// Register a new user.
        /// Note: Only a user with role "Administrator" can register a new user.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody]UserDto data)
        {
            LogMemoryUsage($"RegisterAsync (start)");

            // Check if user is of type Administrator
            int currentUserId = authService.UserId;
            User currentUser = await authService.FindByIdAsync(currentUserId);
            if (currentUser != null 
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator)
            {
                LogMemoryUsage($"RegisterAsync (exit: unauthorized)");
                return ApiErrorHelper.Forbidden("AdminOnly", "Only an administrator can register new users.");
            }

            // map dto to entity
            var user = mapper.Map<User>(data);
            // Ensure Id is 0 for new users (EF Core will auto-generate)
            user.Id = 0;
            if (user.UserType == Core.DataModels.Enums.UserType.NotSet)
            {
                user.UserType = Core.DataModels.Enums.UserType.Customer;
            }

            try
            {
                await authService.CreateAsync(user, data.Password);

                LogMemoryUsage($"RegisterAsync (end)");
                // Return Created with location header instead of CreatedAtAction to avoid routing issues
                var userDto = mapper.Map<UserDto>(user);
                return Created($"/api/Users/{user.Id}", userDto);
            }
            catch (ApplicationException ex)
            {
                LogMemoryUsage($"RegisterAsync (exit: bad request - {ex.Message})");
                return ApiErrorHelper.BadRequest("UserRegistrationFailed", ex.Message);
            }
        }

        /// <summary>
        /// Register a new user.
        /// Note: Only a user with role "Administrator" can register a new user.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] UserDto data)
        {
            LogMemoryUsage($"ChangePasswordAsync (start)");

            // Check if user is of type Administrator
            int currentUserId = authService.UserId;
            User currentUser = await authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator)
            {
                LogMemoryUsage($"ChangePasswordAsync (exit: unauthorized)");
                return ApiErrorHelper.Forbidden("AdminOnly", "Only an administrator can change another user's password.");
            }

            // map dto to entity
            //var user = data.Map<UserDto, User>();

            try
            {
                User user = await authService.ChangePasswordAsync(data.Username, data.Password);

                //User updatedUser = await authService.FindByIdAsync(currentUserId);
                //User vbnfgb = await userRepository.FindSingleAsync<User>(x => x.Where(a => a.Username == username));

                LogMemoryUsage($"ChangePasswordAsync (end)");
                return Ok(user); //(nameof(GetByIdAsync), new { user.Id }, user);
            }
            catch (ApplicationException)
            {
                LogMemoryUsage($"ChangePasswordAsync (exit: bad request)");
                return ApiErrorHelper.BadRequest("ChangePasswordFailed", "Failed to change password for the user. Please check the current password and try again.");
            }
        }

        /// <summary>
        /// Get a list of users.
        /// Note: only a user with role "Administrator" can get a list of users.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            LogMemoryUsage($"GetAllAsync (start)");

            // Check if user is of type Administrator
            int currentUserId = authService.UserId;
            User currentUser = await authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator)
            {
                LogMemoryUsage($"GetAllAsync (exit: unauthorized)");
                return ApiErrorHelper.Forbidden("AdminOnly", "Only an administrator can view the user list.");
            }

            var users = await authService.ListAsync();

            LogMemoryUsage($"GetAllAsync (end)");
            return Ok(mapper.Map<List<UserDto>>(users));
        }

        /// <summary>
        /// Get a user details by ID.
        /// Note: only a user with role "Administrator" can get user details.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            LogMemoryUsage($"GetByIdAsync (start)");

            // Check if user is of type Administrator
            int currentUserId = authService.UserId;
            User currentUser = await authService.FindByIdAsync(currentUserId);
            if (currentUser != null
                && currentUser.UserType != Core.DataModels.Enums.UserType.Administrator)
            {
                LogMemoryUsage($"GetByIdAsync (exit: unauthorized)");
                return ApiErrorHelper.Forbidden("AdminOnly", "Only an administrator can view user details.");
            }

            var user = await authService.FindByIdAsync(id);

            LogMemoryUsage($"GetByIdAsync (end)");
            return Ok(mapper.Map<UserDto>(user));
        }

        /// <summary>
        /// Log memory usage.
        /// </summary>
        /// <param name="MethodName"></param>
        private void LogMemoryUsage(string MethodName)
        {
            if (!_logMemoryUsage.Enabled.Equals("true", StringComparison.InvariantCultureIgnoreCase)) return;

            System.Diagnostics.Process c = System.Diagnostics.Process.GetCurrentProcess();
            string message = $@"{DateTime.Now}  UsersController - {MethodName}: Mem Usage (Working Set): {c.WorkingSet64 / 1024} K | VM Size (Private Bytes): {c.PagedMemorySize64 / 1024} K | GC TotalMemory: {GC.GetTotalMemory(true)} bytes";

            string fileName = _logMemoryUsage.Path;
            System.IO.File.AppendAllText(fileName, message + Environment.NewLine);
        }
    }
}