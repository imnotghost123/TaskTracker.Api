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
    public class UserRepository : BaseRepository<User>, IUserRepo
    {
        public UserRepository(TaskTrackerDbContext context)
            : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
    _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}
