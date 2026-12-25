using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Common.Interfaces.Resposibilities
{
    public interface IBaseRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);

        Task<IEnumerable<T>> GetAllAsync();

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

    }
}
