using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Application.Common.Interfaces.MessageQueue
{
    public record ProjectAssignedMessage(
        Guid ProjectId, string ProjectName, string Username, string Email);

    public interface IMessagePublisher
    {
        Task PublishAsync(ProjectAssignedMessage message, CancellationToken cancellationToken);
    }

    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken);
    }
}
