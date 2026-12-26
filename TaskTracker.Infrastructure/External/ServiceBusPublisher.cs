using Azure.Messaging.ServiceBus;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TaskTracker.Application.Common.Interfaces.MessageQueue;

namespace TaskTracker.Infrastructure.External
{
    public class ServiceBusPublisher(ServiceBusClient client) : IMessagePublisher
    {
        public const string QueueName = "project-assigned";
        private readonly ServiceBusSender _sender = client.CreateSender(QueueName);

        public Task PublishAsync(ProjectAssignedMessage message, CancellationToken cancellationToken)
        {
            var busMessage = new ServiceBusMessage(JsonSerializer.Serialize(message))
            {
                ContentType = "application/json",
                MessageId = Guid.NewGuid().ToString()
            };

            return _sender.SendMessageAsync(busMessage, cancellationToken);
        }
    }
}
