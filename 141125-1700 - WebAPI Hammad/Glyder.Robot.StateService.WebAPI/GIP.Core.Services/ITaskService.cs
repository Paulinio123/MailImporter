using GIP.Core.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIP.Core.Services
{
    public interface ITaskService : ITenantService
    {
        Task<AddTaskResponse> AddTaskAsync(AddTaskRequest request);
        Task<GetTaskResponse> GetTaskAsync(int taskId, bool mustCheckUserId);
        Task<GetTaskSimpleResponse> GetTaskSimpleAsync(int taskId, bool mustCheckUserId);
        Task<GetTaskResultXmlResponse> GetTaskResultXmlAsync(int taskId, bool mustCheckUserId);
        Task<GetTaskXmlResponse> GetTaskXmlAsync(int taskId, bool mustCheckUserId);
        Task<GetTaskInternalXmlResponse> GetTaskInternalXmlAsync(int taskId, bool mustCheckUserId);
        Task<SetTaskRetrievedResponse> SetRetrievedAsync(int id);
        Task<List<int>> ListOpenAsync(bool mustCheckUserId);
        Task<List<int>> ListFinishedAsync(bool mustCheckUserId);
        Task<bool> DeleteAsync(int pdfId, bool mustCheckUserId);
        Task<GetTaskResponse> CheckHashAsync(string md5Hash, int interval);
    }
}
