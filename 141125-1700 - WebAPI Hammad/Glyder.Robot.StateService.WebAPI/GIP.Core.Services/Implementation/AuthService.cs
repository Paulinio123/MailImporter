using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using GIP.Core.DataAccess;
using GIP.Core.DataModels.Entities;
using GIP.Core.Repositories;
using GIP.Core.Services.Models;
using GIP.Core.ViewModels;
using GIP.Core.ViewModels.Dto.Request;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OtpNet;

namespace GIP.Core.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> userRepository;
        private readonly DataContext _dataContext;
        private readonly IConfiguration _configuration;
        private LogMemoryUsage _logMemoryUsage;

        public int UserId { get; set; }

        public AuthService(IRepository<User> userRepository, DataContext dataContext, IConfiguration configuration)
        {
            this.userRepository = userRepository;
            _dataContext = dataContext;
            _configuration = configuration;
            _logMemoryUsage = configuration.GetSection("LogMemoryUsage")?.Get<LogMemoryUsage>();
        }

        public async Task<User> AuthenticateAsync(AuthenticateInput data)
        {
            LogMemoryUsage($"AuthenticateAsync (start)");

            if (string.IsNullOrEmpty(data.Username) || string.IsNullOrEmpty(data.Password))
            {
                LogMemoryUsage($"AuthenticateAsync (exit: no username and password)");
                return null;
            }

            var user = await userRepository.FindSingleAsync<User>(x => x.Where(a => a.Username == data.Username));

            // check if username exists
            if (user == null)
            {
                LogMemoryUsage($"AuthenticateAsync (exit: user does not exist)");
                return null;
            }

            // check if password is correct
            if (!VerifyPasswordHash(data.Password, user.PasswordHash, user.PasswordSalt))
            {
                LogMemoryUsage($"AuthenticateAsync (exit: incorrect password)");
                return null;
            }
            // authentication successful
            LogMemoryUsage($"AuthenticateAsync (end)");
            return user;
        }

        public async Task<List<User>> ListAsync()
        {
            return await userRepository.ListAsync();
        }

        public async Task<User> FindByIdAsync(int id)
        {
            return await userRepository.FindByIdAsync(id);
        }
        public async Task<User> CreateAsync(User user, string password)
        {
            LogMemoryUsage($"CreateAsync (start)");

            // validation
            if (string.IsNullOrWhiteSpace(password))
                throw new ApplicationException("Password is required");

            if (await userRepository.FindSingleAsync<User>(q => q.Where(x => x.Username == user.Username)) != null)
                throw new ApplicationException($"Username {user.Username} is already taken");

            byte[] passwordHash, passwordSalt;
            CreatePasswordHash(password, out passwordHash, out passwordSalt);

            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            user.Disabled = false;

            await userRepository.AddAsync(user);

            LogMemoryUsage($"CreateAsync (end)");
            return user;
        }

        public async Task<User> ChangePasswordAsync(string username, string password)
        {
            LogMemoryUsage($"ChangePasswordAsync (start)");

            // validation
            if (string.IsNullOrWhiteSpace(password))
                throw new ApplicationException("Password is required");

            if (await userRepository.FindSingleAsync<User>(q => q.Where(x => x.Username == username)) == null)
                throw new ApplicationException($"Username {username} does not exist");

            User user = await userRepository.FindSingleAsync<User>(x => x.Where(a => a.Username == username));

            byte[] passwordHash, passwordSalt;
            CreatePasswordHash(password, out passwordHash, out passwordSalt);

            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            user.Disabled = false;

            userRepository.Update(user);

            LogMemoryUsage($"ChangePasswordAsync (end)");
            return user;
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            LogMemoryUsage($"CreatePasswordHash (start)");

            if (password == null) throw new ArgumentNullException("password");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Value cannot be empty or whitespace only string.", "password");

            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }

            LogMemoryUsage($"CreatePasswordHash (end)");
        }

        private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (password == null) throw new ArgumentNullException("password");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Value cannot be empty or whitespace only string.", "password");
            if (storedHash.Length != 64) throw new ArgumentException("Invalid length of password hash (64 bytes expected).", "passwordHash");
            if (storedSalt.Length != 128) throw new ArgumentException("Invalid length of password salt (128 bytes expected).", "passwordHash");

            using (var hmac = new HMACSHA512(storedSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                for (int i = 0; i < computedHash.Length; i++)
                    if (computedHash[i] != storedHash[i])
                    {
                        return false;
                    }
            }

            return true;
        }

        public async Task<bool> IsTokenValidatedAsync(ClaimsPrincipal context)
        {
            try
            {
                return await GetUserFromClaimAsync(context) != null;
            }
            catch
            {
                return false;
            }
        }

        public User GetUserFromClaim(ClaimsPrincipal context)
        {
            // Synchronous version for backward compatibility
            // Note: Use GetUserFromClaimAsync for better async/await pattern
            var idFromToken = context.Claims.FirstOrDefault(q => q.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idFromToken))
                return null;
            
            // Use synchronous repository method to avoid blocking
            var userId = Convert.ToInt32(idFromToken);
            return userRepository.FindByIdAsync(userId).GetAwaiter().GetResult();
        }

        public async Task<User> GetUserFromClaimAsync(ClaimsPrincipal context)
        {
            LogMemoryUsage($"GetUserFromClaimAsync (start)");
            var idFromToken = context.Claims.FirstOrDefault(q => q.Type == ClaimTypes.NameIdentifier)?.Value;

            LogMemoryUsage($"GetUserFromClaimAsync (end)");
            return await FindByIdAsync(Convert.ToInt32(idFromToken));
        }

        // ============================================
        // New methods for Scansys Users (from scansys_backend)
        // ============================================

        public async Task<(bool success, string message, Users? user)> RegisterCompanyAsync(CompanyRegisterRequest companyRegistration)
        {
            if (companyRegistration == null)
            {
                return (false, "Invalid registration data.", null);
            }

            var existingUser = await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Email == companyRegistration.Email && !u.IsDeleted);
            if (existingUser != null)
            {
                return (false, "Company already registered", null);
            }

            if (companyRegistration.Password != companyRegistration.ConfirmPassword)
            {
                return (false, "Invalid credentials. Please try again.", null);
            }

            var inviteToken = companyRegistration.InvitationToken?.Trim();
            if (!string.IsNullOrEmpty(inviteToken))
            {
                return await RegisterWithOrganizationInvitationAsync(companyRegistration, inviteToken);
            }

            var organizationId = Guid.NewGuid();

            var companyUser = new Users
            {
                Email = companyRegistration.Email,
                CompanyName = companyRegistration.CompanyName,
                PasswordHashed = HashPassword(companyRegistration.Password),
                OrganizationId = organizationId,
                // Default role is User; promotion to Administrator is done explicitly by an Administrator.
                OrganizationRole = "User",
                Role = UserRole.User
            };

            _dataContext.ScansysUsers.Add(companyUser);
            await _dataContext.SaveChangesAsync();

            var organization = new Organization
            {
                Id = organizationId,
                Name = companyRegistration.CompanyName?.Trim() ?? companyRegistration.Email,
                CreatedByUserId = companyUser.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            };
            _dataContext.Organizations.Add(organization);
            await _dataContext.SaveChangesAsync();
            return (true, "User registered successfully", companyUser);
        }

        private async Task<(bool success, string message, Users? user)> RegisterWithOrganizationInvitationAsync(
            CompanyRegisterRequest companyRegistration,
            string invitationToken)
        {
            var normalizedEmail = (companyRegistration.Email ?? string.Empty).Trim().ToLowerInvariant();

            var invitation = await _dataContext.OrganizationInvitations
                .FirstOrDefaultAsync(i => i.InvitationToken == invitationToken);
            if (invitation == null)
                return (false, "Invitation not found.", null);
            if (invitation.Status != "pending")
                return (false, "Invitation is no longer valid.", null);
            if (invitation.ExpiresAt < DateTime.UtcNow)
                return (false, "Invitation has expired.", null);
            if (!string.Equals(invitation.InviteeEmail, normalizedEmail, StringComparison.OrdinalIgnoreCase))
                return (false, "Email must match the invited address.", null);

            var orgOk = await _dataContext.Organizations.AsNoTracking()
                .AnyAsync(o => o.Id == invitation.OrganizationId && o.DeletedAt == null);
            if (!orgOk)
                return (false, "Organization is not available for this invitation.", null);

            int? activeAdministrationId = null;
            if (invitation.AdministrationId.HasValue)
            {
                var invitedAdministrationExists = await _dataContext.OrganizationalSettings
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == invitation.AdministrationId.Value &&
                        x.OrganizationId == invitation.OrganizationId &&
                        x.DeletedAt == null);
                activeAdministrationId = invitedAdministrationExists ? invitation.AdministrationId : null;
            }

            if (!activeAdministrationId.HasValue)
            {
                var defaultAdministration = await _dataContext.OrganizationalSettings
                    .AsNoTracking()
                    .Where(x => x.OrganizationId == invitation.OrganizationId && x.DeletedAt == null)
                    .OrderByDescending(x => x.IsPrimary)
                    .ThenBy(x => x.Id)
                    .FirstOrDefaultAsync();
                activeAdministrationId = defaultAdministration?.Id;
            }

            var companyUser = new Users
            {
                Email = normalizedEmail,
                CompanyName = companyRegistration.CompanyName?.Trim() ?? normalizedEmail,
                PasswordHashed = HashPassword(companyRegistration.Password),
                OrganizationId = invitation.OrganizationId,
                OrganizationRole = "User",
                Role = UserRole.User,
                CreatedByUserId = invitation.InvitedByUserId,
                ActiveAdministrationId = activeAdministrationId
            };

            _dataContext.ScansysUsers.Add(companyUser);

            invitation.Status = "accepted";
            invitation.UpdatedAt = DateTime.UtcNow;

            await _dataContext.SaveChangesAsync();
            return (true, "User registered successfully and joined the invited organization.", companyUser);
        }

        public async Task<(bool success, string message, Users? user)> LoginCompanyAsync(LoginRequest companyLogin)
        {
            var company = await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Email == companyLogin.Email && 
                    u.PasswordHashed == HashPassword(companyLogin.Password) &&
                    !u.IsDeleted);
            
            if (company == null)
            {
                return (false, "Invalid login data.", null);
            }
            if (company.OrganizationId.HasValue)
            {
                var organizationDeleted = await _dataContext.Organizations
                    .AsNoTracking()
                    .AnyAsync(o => o.Id == company.OrganizationId.Value && o.DeletedAt != null);
                if (organizationDeleted)
                    return (false, "This account has been deactivated.", null);
            }

            // Backward compatibility for accounts created before organization flow existed.
            if (!company.OrganizationId.HasValue)
            {
                var orgId = Guid.NewGuid();
                company.OrganizationId = orgId;
                if (string.IsNullOrWhiteSpace(company.OrganizationRole))
                    company.OrganizationRole = "User";
                if (company.Role == 0)
                    company.Role = UserRole.User;

                var orgExists = await _dataContext.Organizations.AnyAsync(o => o.Id == orgId);
                if (!orgExists)
                {
                    _dataContext.Organizations.Add(new Organization
                    {
                        Id = orgId,
                        Name = company.CompanyName?.Trim() ?? company.Email,
                        CreatedByUserId = company.Id,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Status = "active"
                    });
                }

                await _dataContext.SaveChangesAsync();
            }

            return (true, "Login Successful", company);
        }

        public async Task<(bool success, string message)> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            var user = await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);
            if (user == null)
                return (false, "No account found with this email.");

            // Generate secure token
            user.ResetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);

            await _dataContext.SaveChangesAsync();

            // Build reset link using AppBaseUrl so it can be switched between localhost and production.
            var appBaseUrl = _configuration["AppBaseUrl"] ?? "https://mailimporter.cimonline.eu";
            var resetLink = $"{appBaseUrl.TrimEnd('/')}/reset-password?token={Uri.EscapeDataString(user.ResetToken)}";
            await SendResetEmailAsync(user.Email, resetLink);

            return (true, "Password reset link has been sent to your email.");
        }

        public async Task<(bool success, string message)> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _dataContext.ScansysUsers.FirstOrDefaultAsync(u =>
                u.ResetToken == request.Token && u.ResetTokenExpiry > DateTime.UtcNow && !u.IsDeleted);

            if (user == null)
                return (false, "Invalid or expired token.");

            if (request.NewPassword != request.ConfirmPassword)
                return (false, "Passwords do not match.");

            user.PasswordHashed = HashPassword(request.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            await _dataContext.SaveChangesAsync();

            return (true, "Password reset successful.");
        }

        public string GenerateJwtToken(Users user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? _configuration["Authentication:Secret"] ?? ""));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("UserId", user.Id.ToString()),
                new Claim("CompanyName", user.CompanyName),
                new Claim("OrganizationId", user.OrganizationId?.ToString() ?? string.Empty),
                new Claim("OrganizationRole", user.OrganizationRole ?? "User"),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"] ?? "Scansys",
                audience: jwtSettings["Audience"] ?? "Scansys",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<List<Users>> ListCompaniesAsync()
        {
            return await _dataContext.ScansysUsers
                .Where(u => !u.IsDeleted)
                .ToListAsync();
        }

        public async Task<(List<Users> items, int totalCount)> ListCompaniesPagedAsync(string search, int page, int pageSize, string excludeEmail = null)
        {
            var query = _dataContext.ScansysUsers
                .Where(u => !u.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(excludeEmail))
            {
                var exclude = excludeEmail.Trim();
                query = query.Where(u => u.Email == null || u.Email.ToLower() != exclude.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(u =>
                    (u.Email != null && u.Email.Contains(term)) ||
                    (u.CompanyName != null && u.CompanyName.Contains(term)));
            }

            int totalCount = await query.CountAsync();

            if (pageSize < 1) pageSize = 10;
            if (page < 1) page = 1;
            var items = await query
                .OrderBy(u => u.CompanyName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Users> GetCompanyByIdAsync(Guid id)
        {
            return await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        }

        public async Task<(bool success, string message)> UpdateCompanyAsync(Guid id, UpdateCompanyRequest request)
        {
            if (request == null)
                return (false, "Invalid request.");

            var company = await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (company == null)
                return (false, "Customer not found.");

            if (!string.IsNullOrWhiteSpace(request.Email))
                company.Email = request.Email.Trim();
            if (!string.IsNullOrWhiteSpace(request.CompanyName))
                company.CompanyName = request.CompanyName.Trim();
            if (!string.IsNullOrWhiteSpace(request.NewPassword))
                company.PasswordHashed = HashPassword(request.NewPassword);

            await _dataContext.SaveChangesAsync();
            return (true, "Customer updated successfully.");
        }

        public async Task<(bool success, string message)> UpdateCompanyPlatformRoleAsync(Guid id, string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return (false, "Role is required.");

            var company = await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (company == null)
                return (false, "Customer not found.");

            UserRole nextRole;
            if (string.Equals(role, nameof(UserRole.Administrator), StringComparison.OrdinalIgnoreCase))
                nextRole = UserRole.Administrator;
            else if (string.Equals(role, nameof(UserRole.User), StringComparison.OrdinalIgnoreCase))
                nextRole = UserRole.User;
            else
                return (false, "Role must be Administrator or User.");

            company.Role = nextRole;
            await _dataContext.SaveChangesAsync();
            return (true, "Customer role updated successfully.");
        }

        public async Task<bool> DeleteCompanyAsync(Guid id)
        {
            var company = await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            if (company == null)
                return false;

            var now = DateTime.UtcNow;
            company.IsDeleted = true;
            company.DeletedAt = now;

            await _dataContext.SaveChangesAsync();
            return true;
        }

        public async Task<(bool success, string message)> RestoreCompanyAsync(Guid id)
        {
            var company = await _dataContext.ScansysUsers
                .FirstOrDefaultAsync(u => u.Id == id);
            if (company == null)
                return (false, "Customer not found.");
            if (!company.IsDeleted)
                return (false, "Customer is already active.");

            company.IsDeleted = false;
            company.DeletedAt = null;
            await _dataContext.SaveChangesAsync();
            return (true, "Customer restored successfully.");
        }

        public async System.Threading.Tasks.Task<(string secretBase32, string qrCodeUrl)?> StartTwoFactorSetupAsync(Guid userId)
        {
            var user = await _dataContext.ScansysUsers.FindAsync(userId);
            if (user == null || user.IsDeleted) return null;

            var key = KeyGeneration.GenerateRandomKey(20);
            var secretBase32 = Base32Encoding.ToString(key);
            // Normalize for Google Authenticator: no spaces, no padding (per Key URI Format spec)
            secretBase32 = secretBase32.Replace(" ", "").TrimEnd('=').Trim();
            user.TwoFactorSecret = secretBase32;
            user.TwoFactorEnabled = false;
            await _dataContext.SaveChangesAsync();

            // otpauth format: label = "Issuer:Account" (URI-encoded), issuer in query; secret without padding
            var label = Uri.EscapeDataString("ScanSys:" + user.Email);
            var qrCodeUrl = $"otpauth://totp/{label}?secret={secretBase32}&issuer=ScanSys";
            return (secretBase32, qrCodeUrl);
        }

        public async System.Threading.Tasks.Task<(bool success, string message)> EnableTwoFactorAsync(Guid userId, string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 6)
                return (false, "Please enter the 6-digit code from your authenticator app.");
            var user = await _dataContext.ScansysUsers.FindAsync(userId);
            if (user == null || user.IsDeleted) return (false, "User not found.");
            if (string.IsNullOrEmpty(user.TwoFactorSecret)) return (false, "2FA setup not started. Call setup first.");
            if (!VerifyTotpCode(user.TwoFactorSecret, code.Trim())) return (false, "Invalid or expired code. Please try again.");
            user.TwoFactorEnabled = true;
            await _dataContext.SaveChangesAsync();
            return (true, "Two-factor authentication enabled.");
        }

        public async System.Threading.Tasks.Task DisableTwoFactorAsync(Guid userId)
        {
            var user = await _dataContext.ScansysUsers.FindAsync(userId);
            if (user == null || user.IsDeleted) return;
            user.TwoFactorSecret = null;
            user.TwoFactorEnabled = false;
            await _dataContext.SaveChangesAsync();
        }

        public async Task<bool> VerifyTwoFactorCodeAsync(Guid userId, string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 6) return false;
            var user = await _dataContext.ScansysUsers.FindAsync(userId);
            if (user == null || user.IsDeleted || string.IsNullOrEmpty(user.TwoFactorSecret)) return false;
            return VerifyTotpCode(user.TwoFactorSecret, code.Trim());
        }

        private static bool VerifyTotpCode(string secretBase32, string code)
        {
            try
            {
                var normalized = (secretBase32 ?? "").Replace(" ", "").Trim();
                if (string.IsNullOrEmpty(normalized)) return false;
                var key = Base32Encoding.ToBytes(normalized);
                var totp = new Totp(key);
                return totp.VerifyTotp(code, out _, window: null);
            }
            catch { return false; }
        }

        public string GenerateTwoFactorPendingToken(Guid userId, string email)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? _configuration["Authentication:Secret"] ?? ""));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim("UserId", userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim("2fa_pending", "true")
            };
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"] ?? "Scansys",
                audience: jwtSettings["Audience"] ?? "Scansys",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public (Guid? userId, string? email) ValidateTwoFactorPendingToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return (null, null);
            try
            {
                var jwtSettings = _configuration.GetSection("Jwt");
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? _configuration["Authentication:Secret"] ?? ""));
                var handler = new JwtSecurityTokenHandler();
                var principal = handler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out _);
                if (principal.FindFirstValue("2fa_pending") != "true") return (null, null);
                var userIdStr = principal.FindFirstValue("UserId");
                var email = principal.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId)) return (null, null);
                return (userId, email);
            }
            catch { return (null, null); }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        public async System.Threading.Tasks.Task SendNewCustomerPasswordEmailAsync(string toEmail, string companyName, string password)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                return;
            await SendAccountCreatedEmailAsync(toEmail, companyName, password);
        }

        private async System.Threading.Tasks.Task SendResetEmailAsync(string toEmail, string resetLink)
        {
            var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "noreply@scansys.com";
            var fromPassword = _configuration["EmailSettings:FromPassword"] ?? "";

            if (string.IsNullOrEmpty(fromPassword))
            {
                Console.WriteLine($"[DEBUG] Password reset link for {toEmail}: {resetLink}");
                return;
            }

            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential(fromEmail, fromPassword);

                var mail = new MailMessage();
                mail.From = new MailAddress(fromEmail, "ScanSys");
                mail.To.Add(toEmail);
                mail.Subject = "Reset Your Password";
                mail.Body = $@"
Hi,
You requested a password reset. Click the link below:
{resetLink}

This link is valid for 1 hour.
";

                await smtp.SendMailAsync(mail);
            }
        }

        private async System.Threading.Tasks.Task SendAccountCreatedEmailAsync(string toEmail, string companyName, string password)
        {
            var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "noreply@scansys.com";
            var fromPassword = _configuration["EmailSettings:FromPassword"] ?? "";
            var appBaseUrl = _configuration["AppBaseUrl"] ?? "";

            if (string.IsNullOrEmpty(fromPassword))
            {
                Console.WriteLine($"[DEBUG] New account created for {toEmail}. Password would be sent by email if EmailSettings were configured.");
                return;
            }

            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential(fromEmail, fromPassword);

                var mail = new MailMessage();
                mail.From = new MailAddress(fromEmail, "ScanSys");
                mail.To.Add(toEmail);
                mail.Subject = "Your account has been created";
                mail.Body = $@"
Hello,

An account has been created for you.

Company name: {companyName}
Email (login): {toEmail}
Password: {password}

Please sign in and change your password if you wish (use Forgot Password on the login page).

Sign in: {appBaseUrl.TrimEnd('/')}
";

                await smtp.SendMailAsync(mail);
            }
        }

        private void LogMemoryUsage(string MethodName)
        {
            if (_logMemoryUsage == null || !_logMemoryUsage.Enabled.Equals("true", StringComparison.InvariantCultureIgnoreCase)) return;

            System.Diagnostics.Process c = System.Diagnostics.Process.GetCurrentProcess();
            string message = $@"{DateTime.Now} AuthService - {MethodName}: Mem Usage (Working Set): {c.WorkingSet64 / 1024} K | VM Size (Private Bytes): {c.PagedMemorySize64 / 1024} K | GC TotalMemory: {GC.GetTotalMemory(true)} bytes";

            string fileName = _logMemoryUsage.Path;
            System.IO.File.AppendAllText(fileName, message + Environment.NewLine);
        }
    }
}