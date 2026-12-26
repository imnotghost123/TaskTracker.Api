using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain.Entities;


namespace TaskTracker.Infrastructure.Persistence
{
    //DbContext class provide query ,Adding and so on method
    public class TaskTrackerDbContext : DbContext
    {
        //DbContextOptions database configuration from Dependency Injection. (manage pool of database connections and so on)
        public TaskTrackerDbContext(
    DbContextOptions<TaskTrackerDbContext> options)
    : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Project> Projects => Set<Project>();

        public DbSet<TaskItem> Tasks => Set<TaskItem>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(TaskTrackerDbContext).Assembly);
        }
    }
}
