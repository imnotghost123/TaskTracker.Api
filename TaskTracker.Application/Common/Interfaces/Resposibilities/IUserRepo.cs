using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Common.Interfaces.Resposibilities
{
    public interface IUserRepo : IBaseRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);

        //Task<User?> GetByExternalUserIdAsync(Guid externalUserId);

        //Task<bool> IsEmailExistsAsync(string email);
    }
}
