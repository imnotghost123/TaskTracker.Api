using System;
using System.Collections.Generic;
using System.Text;


using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Application.Common.Interfaces.Resposibilities
{
    public interface ITaskItemRepo : IBaseRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetByProjectIdAsync(Guid projectId);

    }
}
