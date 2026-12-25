using System;
using System.Collections.Generic;
using System.Text;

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

        private Project() { }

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

        private void AddTask(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            _tasks.Add(task);
        }

    }

    public record TaskItemInput(
    string Title,
    string Description,
    int Priority,
    DateTime? DueDate = null
);
}
