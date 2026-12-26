using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Common.Interfaces.Resposibilities
{
    public interface IBaseRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id,CancellationToken cancellationToken=default);

        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken=default);

        Task AddAsync(T entity, CancellationToken cancellationToken = default);

        void Update(T entity, CancellationToken cancellationToken = default);

        void Delete(T entity);

    }
}
