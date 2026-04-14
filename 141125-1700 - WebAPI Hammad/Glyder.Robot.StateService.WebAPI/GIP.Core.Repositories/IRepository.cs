using GIP.Core.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GIP.Core.Repositories
{
    public interface IRepository<T> where T: IEntity
    {
        Task<T> FindByIdAsync(int id);

        Task<List<T>> ListAsync();

        Task<List<T>> ListAsync<TPRoperty>(
            Func<IQueryable<T>, IQueryable<T>> predicateAction,
            Expression<Func<T, TPRoperty>> include = null);

        Task<T> FindSingleAsync<TPRoperty>(
            Func<IQueryable<T>, IQueryable<T>> predicateAction,
            Expression<Func<T, TPRoperty>> include = null);

        Task<T> AddAsync(T entity);

        T Update(T entity);

        void Remove(T entity);
    }
}
