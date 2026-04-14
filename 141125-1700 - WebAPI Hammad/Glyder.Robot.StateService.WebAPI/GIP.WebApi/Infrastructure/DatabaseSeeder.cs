using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.DataModels.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GIP.WebApi.Infrastructure;

public class DatabaseSeeder
{
    private readonly DataContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(DataContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async System.Threading.Tasks.Task SeedDefaultUsersAsync()
    {
        try
        {
            await AddDefaultUserAsync("kcadmin", "VdzjPY8!zKV9d(Tu", UserType.Administrator, "", "Built-in administrator for KC Nederland", "");
            await AddDefaultUserAsync("kcdispatcher", "zGX3Pws@Y8Sh$6c2", UserType.Api, "", "Built-in API user for the JobDispatcher", "");
            await AddDefaultUserAsync("kcengineuser", "m5zDABQ@)E7oFMxR", UserType.Api, "", "Built-in API user for the Engine", "");
            await AddDefaultUserAsync("kceditoruser", "(g6cc$Qn6#q2mCk2", UserType.TemplateEditor, "", "Built-in TemplateEditor user", "");
            await AddDefaultUserAsync("kctemplatelibrary", "kCv4HM$v8vC*fwWZ", UserType.Api, "", "Built-in TemplateLibrary user", "");
            await AddDefaultUserAsync("kccustomer", "g7kp(bwm!v5EipGF", UserType.Customer, "", "Built-in Customer user", "");

            _logger.LogInformation("Default users seeded successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding default users.");
            throw;
        }
    }

    private async System.Threading.Tasks.Task<int> AddDefaultUserAsync(string userName, string password, UserType userType, string firstName, string lastName, string email)
    {
        User user = _context.Users.FirstOrDefault(x => x.Username == userName);

        byte[] passwordSalt;
        byte[] passwordHash;
        using (var hmac = new HMACSHA512())
        {
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        if (user == null)
        {
            _context.Users.Add(new User
            {
                Username = userName,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                UserType = userType,
                FirstName = firstName,
                LastName = lastName,
                Email = email
            });
        }
        else
        {
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            user.UserType = userType;
            user.FirstName = firstName;
            user.LastName = lastName;
            user.Email = email;
        }

        return await _context.SaveChangesAsync();
    }
}

