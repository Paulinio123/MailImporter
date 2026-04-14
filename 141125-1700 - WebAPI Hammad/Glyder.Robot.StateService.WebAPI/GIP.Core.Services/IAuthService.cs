using GIP.Core.DataModels.Entities;
using GIP.Core.Services.Models;
using GIP.Core.ViewModels.Dto.Request;
using System.Collections.Generic;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GIP.Core.Services
{
    public interface IAuthService : ITenantService
    {
        Task<User> AuthenticateAsync(AuthenticateInput data);
        Task<List<User>> ListAsync();
        Task<User> FindByIdAsync(int id);
        Task<User> CreateAsync(User user, string password);
        Task<User> ChangePasswordAsync(string username, string password);
        Task<bool> IsTokenValidatedAsync(ClaimsPrincipal context);
        User GetUserFromClaim(ClaimsPrincipal context);
        Task<User> GetUserFromClaimAsync(ClaimsPrincipal context);
        
        // Scansys Users (Company) methods
        Task<(bool success, string message, Users? user)> RegisterCompanyAsync(CompanyRegisterRequest companyRegistration);
        Task<(bool success, string message, Users? user)> LoginCompanyAsync(LoginRequest companyLogin);
        Task<(bool success, string message)> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<(bool success, string message)> ResetPasswordAsync(ResetPasswordRequest request);
        string GenerateJwtToken(Users user);
        Task<List<Users>> ListCompaniesAsync();
        /// <summary>List customers with optional search (company name or email) and pagination. Optionally exclude a customer by email (e.g. current super admin).</summary>
        Task<(List<Users> items, int totalCount)> ListCompaniesPagedAsync(string search, int page, int pageSize, string excludeEmail = null);
        Task<Users> GetCompanyByIdAsync(Guid id);
        Task<(bool success, string message)> UpdateCompanyAsync(Guid id, UpdateCompanyRequest request);
        Task<(bool success, string message)> UpdateCompanyPlatformRoleAsync(Guid id, string role);
        Task<bool> DeleteCompanyAsync(Guid id);
        Task<(bool success, string message)> RestoreCompanyAsync(Guid id);
        /// <summary>Sends the given password to the customer's email (e.g. when super admin creates the account).</summary>
        System.Threading.Tasks.Task SendNewCustomerPasswordEmailAsync(string toEmail, string companyName, string password);

        // Two-factor authentication (TOTP)
        /// <summary>Start 2FA setup: generate and store secret, return secret and QR URL. Call EnableTwoFactorAsync after user scans and enters code.</summary>
        System.Threading.Tasks.Task<(string secretBase32, string qrCodeUrl)?> StartTwoFactorSetupAsync(Guid userId);
        /// <summary>Verify code and enable 2FA for the user.</summary>
        System.Threading.Tasks.Task<(bool success, string message)> EnableTwoFactorAsync(Guid userId, string code);
        /// <summary>Disable 2FA and clear secret.</summary>
        System.Threading.Tasks.Task DisableTwoFactorAsync(Guid userId);
        /// <summary>Verify a 6-digit TOTP code for the user (e.g. at login).</summary>
        Task<bool> VerifyTwoFactorCodeAsync(Guid userId, string code);
        /// <summary>Generate a short-lived token to complete 2FA at login. Valid 5 minutes.</summary>
        string GenerateTwoFactorPendingToken(Guid userId, string email);
        /// <summary>Validate the 2FA pending token; returns userId and email if valid.</summary>
        (Guid? userId, string? email) ValidateTwoFactorPendingToken(string token);
    }
}
