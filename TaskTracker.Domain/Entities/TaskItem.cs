using TaskTracker.Domain.Enums;
using TaskTracker.Domain.Event;

namespace TaskTracker.Domain.Entities
{
    public class TaskItem
    {
        private readonly List<TaskAssignedEvent> _events = new();

        public Guid Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public TrackTaskStatus Status { get; private set; } = TrackTaskStatus.New;
        public int Priority { get; private set; }
        public DateTime? DueDate { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Foreign keys
        public Guid ProjectId { get; private set; }
        public Guid? AssignedToUserId { get; private set; }

        // Navigation properties
        public Project Project { get; private set; } = null!;
        public User? AssignedToUser { get; private set; }

        public IReadOnlyCollection<TaskAssignedEvent> Events => _events.AsReadOnly();

        private TaskItem() { } // for EF Core

        // internal: tasks are created through Project.AddTask
        internal static TaskItem Create(
            string title, string description, Guid projectId,
            int priority, DateTime? dueDate = null)
        {
            if (projectId == Guid.Empty)
                throw new ArgumentException("Project is required.", nameof(projectId));

            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                ProjectId = projectId,
                CreatedAt = DateTime.UtcNow
            };

            task.UpdateDetails(title, description, priority, dueDate);
            return task;
        }

        public void UpdateDetails(
            string title, string description, int priority, DateTime? dueDate)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title is required.", nameof(title));

            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            Priority = priority;
            DueDate = dueDate;
        }

        /// <summary>
        /// Assigns or reassigns the task.
        /// Returns false if this user already has it.
        /// </summary>
        public bool AssignToUser(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user ID.", nameof(userId));

            if (AssignedToUserId == userId)
                return false;

            AssignedToUserId = userId;

            _events.Clear(); // only notify the latest assignee
            _events.Add(new TaskAssignedEvent(Id, Title, userId));
            return true;
        }

        public void UpdateStatus(TrackTaskStatus status)
        {
            if (!Enum.IsDefined(status))
                throw new ArgumentException("Invalid task status.", nameof(status));

            Status = status;
        }

        public void ClearEvents() => _events.Clear();
    }
}