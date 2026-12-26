using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Dtos.Request;

namespace TaskTracker.Application.Common.Dtos.Responses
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
