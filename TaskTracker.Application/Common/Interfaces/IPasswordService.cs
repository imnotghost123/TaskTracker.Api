using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Common.Interfaces
{
    public interface IPasswordService
    {
        string Hash(User user, string password);
        bool Verify(User user, string password);
    }
}
