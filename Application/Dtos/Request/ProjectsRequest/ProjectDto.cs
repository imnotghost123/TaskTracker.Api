using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Request.ProjectsRequest
{
    public class ProjectDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<TaskItemDto> TasksItem { get; set; } = new();
    }
}
