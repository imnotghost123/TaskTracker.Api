using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Common.Dtos.Responses
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
