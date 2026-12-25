using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        // Foreign keys
        public Guid ProjectId { get; private set; }

        public Guid? AssignedToUserId { get; private set; }

        public TrackTaskStatus Status { get; private set; } = TrackTaskStatus.New;

        public int Priority { get; private set; }

        public DateTime? DueDate { get; private set; }

        public DateTime CreatedAt { get; private set; }

        // Navigation properties
        public Project Project { get; private set; } = null!;

        public User? AssignedToUser { get; private set; }

        private TaskItem() { }

        public static TaskItem Create(
            string title,
            string description,
            Guid projectId,
            int priority,
            DateTime? dueDate = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title is required.");

            if (projectId == Guid.Empty)
                throw new ArgumentException("Project is required.");

            return new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = title,
                Description = description,
                ProjectId = projectId,
                Priority = priority,
                DueDate = dueDate,
                Status = TrackTaskStatus.New,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void AssignToUser(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user ID.");

            AssignedToUserId = userId;
        }

        public void UpdateStatus(TrackTaskStatus status)
        {
            if (!Enum.IsDefined(status))
                throw new ArgumentException("Invalid task status.", nameof(status));

            Status = status;
        }
    }
}
