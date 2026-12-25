using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Common.Dtos.Request
{
    public class ProjectDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<TaskItemDto> TasksItem { get; set; } = new();
    }

    public class CreateProjectDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

}
