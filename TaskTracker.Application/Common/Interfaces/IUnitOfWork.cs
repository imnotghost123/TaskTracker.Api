
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces.Resposibilities;

namespace TaskTracker.Application.Common.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepo users { get; }
        ITaskItemRepo taskItem { get; }

        IProjectRepo project { get; }
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task BeginTransactionAsync(CancellationToken ct = default);
        Task CommitAsync(CancellationToken ct = default);
        Task RollbackAsync(CancellationToken ct = default);
    }
}
