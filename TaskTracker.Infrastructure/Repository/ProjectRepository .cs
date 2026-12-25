using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces.Resposibilities;
using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Persistence;
using TaskTracker.Infrastructure.Repositories;

namespace TaskTracker.Infrastructure.Repository
{
    public class ProjectRepository : BaseRepository<Project>, IProjectRepo
    {
        public ProjectRepository(TaskTrackerDbContext context)
            : base(context)
        {
        }
    }
}
