using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Event;

namespace TaskTracker.Domain.Entities
{
    public class Project
    {
        private readonly List<TaskItem> _tasks = new();
        private readonly List<ProjectAssignedEvent> _events = new();

        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public Guid? AssignedUserId { get; private set; }

        public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();
        public IReadOnlyCollection<ProjectAssignedEvent> Events => _events.AsReadOnly();

        private Project() { } // for EF Core

        public static Project Create(string name, string description, IEnumerable<TaskItemInput> tasks)
        {
            ArgumentNullException.ThrowIfNull(tasks);

            var taskInputs = tasks.ToList();
            if (taskInputs.Count == 0)
                throw new ArgumentException("At least one task is required.", nameof(tasks));

            var project = new Project
            {
                Id = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            };

            project.UpdateDetails(name, description);

            foreach (var input in taskInputs)
                project.AddTask(input);

            return project;
        }

        public void UpdateDetails(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.", nameof(name));

            Name = name.Trim();
            Description = description?.Trim() ?? string.Empty;
        }

        public void AddTask(TaskItemInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            _tasks.Add(TaskItem.Create(
                input.Title, input.Description, Id, input.Priority, input.DueDate));
        }

        /// <summary>
        /// Assigns or reassigns the project.
        /// Returns false if this user already has it.
        /// </summary>
        public bool AssignProject(Guid newUserId)
        {
            if (newUserId == Guid.Empty)
                throw new ArgumentException("UserId is required.", nameof(newUserId));

            if (AssignedUserId == newUserId)
                return false; // no change, no email

            AssignedUserId = newUserId;

            // Only the latest assignee should be notified
            _events.Clear();
            _events.Add(new ProjectAssignedEvent(Id, Name, newUserId));

            return true;
        }

        public void ClearEvents() => _events.Clear();
    }

    public record TaskItemInput(
        string Title,
        string Description,
        int Priority,
        DateTime? DueDate = null);
}
