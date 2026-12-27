using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Event
{
    public record TaskAssignedEvent(
        Guid TaskId,
        string Title,
        Guid UserId);
}
