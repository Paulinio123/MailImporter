using GIP.Core.DataModels;
using System.Threading.Tasks;

namespace GIP.Core.Repositories
{
    public interface IBaseSqlRepository<T> where T : class, IEntity
    {
        Task<T> AddAsync(T entity, bool returnInsertedId = true);

        Task<T> UpdateAsync(T entity);
    }
}
