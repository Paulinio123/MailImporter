using GIP.Core.DataModels.Entities;
using GIP.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace GIP.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    public class BaseController : ControllerBase
    {
        private Lazy<User> user;

        public new User User
        {
            get {
                return user.Value;
            }
        }

        public BaseController(
            IHttpContextAccessor httpContextAccessor,
            IAuthService authService)
        {
            user = new Lazy<User>(() => authService.GetUserFromClaim(httpContextAccessor.HttpContext.User));
        }
    }
}
