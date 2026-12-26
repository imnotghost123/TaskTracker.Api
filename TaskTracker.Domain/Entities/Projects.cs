using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Event;

namespace TaskTracker.Domain.Entities
{
    public class Project
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }

        private readonly List<TaskItem> _tasks = new();

        public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();

        public Guid AssignedUserId { get; set; }

        private Project() { }

        private readonly List<ProjectAssignedEvent> _events = new();
        public IReadOnlyCollection<ProjectAssignedEvent> Events => _events;

        public static Project Create(
            string name,
            string description,
            IEnumerable<TaskItemInput> tasks)
        {
            var taskInputs = tasks?.ToList()
                ?? throw new ArgumentException("Tasks are required.");

            if (taskInputs.Count == 0)
                throw new ArgumentException("At least one task is required.");

            var project = new Project
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var task in taskInputs)
            {
                var taskItem = TaskItem.Create(
                    task.Title,
                    task.Description,
                    project.Id,
                    task.Priority,
                    task.DueDate
                );

                project._tasks.Add(taskItem);
            }

            return project;
        }






        public void AssignTo(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required.", nameof(userId));

            // already assigned to this worker: don't notify again
            if (AssignedUserId == userId)
                return;

            AssignedUserId = userId;
            _events.Add(new ProjectAssignedEvent(Id, Name, userId));
        }

        public void ClearEvents() => _events.Clear();
    }

    public record TaskItemInput(
    string Title,
    string Description,
    int Priority,
    DateTime? DueDate = null
);
}
