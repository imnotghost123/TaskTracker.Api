using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Event
{
    public record ProjectAssignedEvent(Guid ProjectId, string ProjectName, Guid UserId);
}
