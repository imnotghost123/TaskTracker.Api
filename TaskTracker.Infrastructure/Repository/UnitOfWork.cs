using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Application.Common.Interfaces.Resposibilities;
using TaskTracker.Infrastructure.Persistence;

namespace TaskTracker.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaskTrackerDbContext _context;
        private IDbContextTransaction? _transaction;
        public IUserRepo users { get; }
        public ITaskItemRepo taskItem { get; }

        public IProjectRepo project { get; }

        public UnitOfWork(
            TaskTrackerDbContext context,
            IUserRepo users,
            ITaskItemRepo taskItem,
            IProjectRepo project)
        {
            _context = context;
            this.users = users;
            this.taskItem = taskItem;
            this.project = project;
        }

        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken ct = default) =>
    _transaction = await _context.Database.BeginTransactionAsync(ct);

        public async Task CommitAsync(CancellationToken ct = default)
        {
            await _transaction!.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackAsync(CancellationToken ct = default)
        {
            if (_transaction is null) return;

            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
            _context.ChangeTracker.Clear();
        }
    }
}
