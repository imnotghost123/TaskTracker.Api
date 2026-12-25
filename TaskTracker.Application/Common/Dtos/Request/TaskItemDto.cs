using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Common.Dtos.Request
{
    public class TaskItemDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Priority { get; set; }
    }

    public class CreateTaskItemRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
