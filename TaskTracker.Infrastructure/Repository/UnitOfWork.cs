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
    }
}
