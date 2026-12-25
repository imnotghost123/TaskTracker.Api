using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Common.Interfaces.Resposibilities
{
    public interface IProjectRepo : IBaseRepository<Project>
    {
    }
}
