
using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Common.Interfaces;
using TaskTracker.Application.Common.Interfaces.Resposibilities;
using TaskTracker.Infrastructure.Persistence;

namespace TaskTracker.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T>
        where T : class
    {
        protected readonly TaskTrackerDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(TaskTrackerDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken=default)
        {
            return await _dbSet.ToListAsync();
        }

        public async Task AddAsync(T entity, CancellationToken cancellationToken =default)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

    }
}
