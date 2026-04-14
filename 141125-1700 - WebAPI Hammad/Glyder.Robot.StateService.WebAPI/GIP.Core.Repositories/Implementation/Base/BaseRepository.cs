using GIP.Core.DataModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GIP.Core.Repositories.Implementation
{
    public class BaseRepository<T> : IRepository<T> where T : class, IEntity
    {
        protected readonly DbContext dbContext;

        protected DbSet<T> set;

        public BaseRepository(DbContext context)
        {
            dbContext = context;
            set = dbContext.Set<T>();
        }

        public async Task<T> AddAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(T));

            var entry = await set.AddAsync(entity);

            await dbContext.SaveChangesAsync();

            return entry.Entity;
        }

        public T Update(T entity)
        {
            foreach (var property in dbContext.Entry(entity).Properties)
                if (!Equals(property.OriginalValue, property.CurrentValue))
                    property.IsModified = true;

            //dbContext.Entry(entity).State = EntityState.Modified;

            dbContext.SaveChanges();

            return entity;
        }

        public async Task<List<T>> ListAsync()
        {
            return await ListAsync<T>(null);
        }

        public async Task<List<T>> ListAsync<TPRoperty>(
            Func<IQueryable<T>, IQueryable<T>> predicateAction,
            Expression<Func<T, TPRoperty>> include = null)
        {
            IQueryable<T> data;

            if (include != null)
                data = set.Include(include);
            else
                data = set;

            if (predicateAction != null)
                data = predicateAction(data);

            //return await data.ToListAsync();
            return await Task.FromResult(data.ToList());
        }

        public async Task<T> FindByIdAsync(int id)
        {
            return await set.FindAsync(id);
        }

        public void Remove(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            set.Remove(entity);

            dbContext.SaveChanges();
        }

        public async Task<T> FindSingleAsync<TPRoperty>(
            Func<IQueryable<T>, IQueryable<T>> predicateAction, 
            Expression<Func<T, TPRoperty>> include = null)
        {
            IQueryable<T> data;

            if (include != null)
                data = set.Include(include);
            else
                data = set;

            if (predicateAction != null)
                data = predicateAction(data);

            return await data.SingleOrDefaultAsync();
        }
    }
}
