using GIP.Core.DataModels.Enums;
using GIP.Core.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIP.Core.Services
{
    public interface ICheckService
    {
        Task<CheckResponse> GetIsAllowedAsync(string Name, CheckType CheckType);
        Task<CheckResponse> SetIsAllowedAsync(string Name, bool Allowed, CheckType CheckType);
        Task<List<CheckResponse>> ListAllowedAsync(CheckType CheckType);
        Task<List<CheckResponse>> ListAllAsync();
    }
}
