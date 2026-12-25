using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces.Resposibilities;
using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Persistence;
using TaskTracker.Infrastructure.Repositories;

namespace TaskTracker.Infrastructure.Repository
{
    public class TaskItemRepository : BaseRepository<TaskItem>, ITaskItemRepo
    {
        public TaskItemRepository(TaskTrackerDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(Guid projectId)
        {
            return await _dbSet
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();
        }
    }
}
